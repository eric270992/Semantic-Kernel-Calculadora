A continuació tens un fitxer `README.md` complet per al teu projecte de Semantic Kernel amb Injecció de Dependències, estructurat per a una fàcil comprensió a GitHub.

---

# 🧠 Semantic Kernel: Orquestració amb Injecció de Dependències (.NET C#)

Aquest projecte demostra l'ús del *framework* **Semantic Kernel (SK)** de Microsoft per a l'orquestració de models de llenguatge (LLMs), utilitzant **Gemini** com a proveïdor, i implementant un disseny d'aplicació modern amb **Injecció de Dependències (DI)** a través del `IHostedService` de .NET.

## 🎯 Objectiu del Projecte

L'objectiu principal és construir una aplicació de consola robusta que permeti al LLM (Gemini) utilitzar un conjunt d'eines (Plugins) per resoldre tasques complexes.

En aquest exemple, el LLM ha de raonar sobre una equació matemàtica complexa (`4 + 3 - 2 * 2`) i utilitzar les nostres funcions de C# (`Sum`, `Multiply`, etc.) per resoldre-la pas a pas, seguint l'ordre de les operacions.

## 🛠️ Requisits

*   .NET SDK (versió 6.0 o superior).
*   Una clau d'API de Google Gemini.
*   Instal·lació dels paquets NuGet (vegeu l'apartat de Configuració).

## 🚀 Configuració i Execució

### 1. Clau d'API

Assegura't de tenir el teu fitxer de configuració `configs.json` a l'arrel del projecte amb la clau de l'API:

**`configs.json`**

```json
{
  "GeminiSettings": {
    "API_KEY": "AIzaSy...la-teva-clau-secreta-de-gemini",
    "ModelId": "gemini-2.5-flash"
  }
}
```

### 2. Execució

1.  Restaura els paquets:
    ```bash
    dotnet restore
    ```
2.  Executa l'aplicació:
    ```bash
    dotnet run
    ```

**Sortida Esperada:** L'aplicació mostrarà les crides a les funcions de C# que fa el LLM durant la planificació:

```
[SK] Usuari: Calcula el resultat final de 4 + 3 - 2 * 2. Utilitza les teves eines matemàtiques.
----------------------------------
-> CRIDADA: Multiplicació(2, 2)
-> CRIDADA: Suma(4, 3)
-> CRIDADA: Resta(7, 4)
----------------------------------
[SK] Resultat Final: 3
```

## 🧩 Components Clau del Codi

El projecte està estructurat per seguir els principis SOLID utilitzant la Injecció de Dependències (DI).

### 1. Plugins: Les Eines del LLM (`MathPlugin.cs`)

Aquesta classe conté les funcions de C# que el LLM pot utilitzar.

#### Què és una `[KernelFunction]`?

Una `KernelFunction` és l'abstracció central de Semantic Kernel per a una eina. Quan una funció de C# es marca amb l'atribut `[KernelFunction]` i es proporciona una `[Description]`:

*   SK exposa aquesta funció al model de llenguatge.
*   El LLM (Gemini) rep el nom de la funció i la seva descripció (com si fos una documentació).
*   Quan el LLM rep una petició, pot decidir **"cridar la funció"** i generar els arguments necessaris (p. ex., crida `Multiply(2, 2)`).
*   SK intercepta la crida, executa el codi de C#, i retorna el resultat al LLM perquè continuï el seu raonament.

### 2. Orquestració i Execució (`OrchestrationService.cs`)

Aquesta classe és la lògica principal de l'aplicació.

#### Injecció de Dependències amb `IHostedService`

*   **`IHostedService`**: Aquesta interfície de .NET ens permet crear serveis de llarga durada o que s'executen un cop l'aplicació s'inicia (perfecte per a una aplicació de consola).
*   **Injecció del `Kernel`**: El constructor de `OrchestrationService` rep directament l'objecte `Kernel` mitjançant DI. Això assegura que el servei no es preocupi de com es crea o es configura el Kernel (claus, connectors), només de com utilitzar-lo.

La tasca del servei és simple: invocar la funció `InvokePromptAsync(prompt)` al Kernel. El Kernel gestiona automàticament la planificació multi-pas de les crides a les `KernelFunction`.

### 3. Configuració del Kernel i DI (`Program.cs`)

El fitxer principal gestiona la configuració de l'host i el registre de serveis.

#### Flux de la Injecció de Dependències

1.  **Càrrega de Configuració**: Es carrega `configs.json` a `IConfiguration`.
2.  **Registre de Plugins**: `services.AddSingleton<MathPlugin>()` registra les nostres eines.
3.  **Configuració del Kernel**:
    *   S'utilitza `services.AddSingleton(sp => { ... })` per construir el `Kernel`.
    *   Dins d'aquest *factory*, es llegeix la clau de l'API de Gemini des de `IConfiguration`.
    *   S'utilitza `AddGoogleGemini` per configurar el connector.
    *   Es recuperen els `MathPlugin` del contenidor de DI i s'importen al Kernel amb `kernel.ImportPluginFromObject(...)`.
4.  **Execució del Servei**: `services.AddHostedService<OrchestrationService>()` indica al host que executi el nostre servei principal al moment de l'arrencada de l'aplicació.

Aquesta separació garanteix un codi net, fàcilment actualitzable i altament testejable.