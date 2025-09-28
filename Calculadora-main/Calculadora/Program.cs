using System;
using System.Collections.Generic;

namespace Calculadora
{
    class Program
    {
        static void Main(string[] args)
        {
            //retirada de operação inesistente na saida
            // ajuste na ordem de execução
            Queue<Operacoes> filaOperacoes = new();
            filaOperacoes.Enqueue(new Operacoes { valorA = 14, valorB = 8, operador = '-' });
            filaOperacoes.Enqueue(new Operacoes { valorA = 5, valorB = 6, operador = '*' });
            filaOperacoes.Enqueue(new Operacoes { valorA = 2147483647, valorB = 2, operador = '+' });
            filaOperacoes.Enqueue(new Operacoes { valorA = 18, valorB = 3, operador = '/' }); //Implemente o calculo de divisao

            Calculadora calculadora = new();
            
            while (filaOperacoes.Count > 0) //o = deixava em loop infinito
            {
                Operacoes operacao = filaOperacoes.Dequeue(); // Peek() processa apenas um item
                calculadora.calcular(operacao);
                Console.WriteLine($"{operacao.valorA} {operacao.operador} {operacao.valorB} = {operacao.resultado}");
            }
           
        }
    }
}
