using Microsoft.SemanticKernel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SemanticKernel_Operacions.PLUGINS
{
    public class MathPlugin
    {
        [KernelFunction]
        [Description("Suma dos nombres enters")]
        public int Sum(
        [Description("El primer operand")] int input,
        [Description("El segon operand a sumar")] int amount)
        {
            Console.WriteLine($"-> CRIDADA: Suma({input}, {amount})");
            return input + amount;
        }

        [KernelFunction]
        [Description("Resta dos nombres enters")]
        public int Subtract(
            [Description("El nombre inicial")] int input,
            [Description("El nombre a restar")] int amount)
        {
            Console.WriteLine($"-> CRIDADA: Resta({input}, {amount})");
            return input - amount;
        }

        [KernelFunction]
        [Description("Multiplica dos nombres enters")]
        public int Multiply(
            [Description("El primer factor")] int input,
            [Description("El segon factor a multiplicar")] int factor)
        {
            Console.WriteLine($"-> CRIDADA: Multiplicació({input}, {factor})");
            return input * factor;
        }

        [KernelFunction]
        [Description("Divideix dos nombres enters")]
        public int Divide(
            [Description("El dividend")] int input,
            [Description("El divisor")] int divisor)
        {
            if (divisor == 0) throw new ArgumentException("No es pot dividir per zero.");
            Console.WriteLine($"-> CRIDADA: Divisió({input}, {divisor})");
            return input / divisor;
        }
    }
}
