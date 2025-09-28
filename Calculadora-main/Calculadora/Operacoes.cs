namespace Calculadora
{
    public class Operacoes
    {
        
        /*o tipo int é um inteiro de 32 bits assinado (Int32), 
        cujo intervalo vai de: -2.147.483.648  até  2.147.483.647
        como ultrapassou int.MaxValue, foi preciso trocar para long
        */
        public long valorA { get; set; }
        public char operador { get; set; }
        public long valorB { get; set; }
        public decimal resultado { get; set; }

    }
}
