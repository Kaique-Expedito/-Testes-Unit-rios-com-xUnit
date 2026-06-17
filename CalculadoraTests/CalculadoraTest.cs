using CalculadoraExample;

namespace CalculadoraTests
{
    public class CalculadoraTest
    {
        [Fact]
        public void Somar()
        {
            Assert.Equal(4, Calculadora.Somar(2, 2));
        }

        [Fact]
        public void Subtrair()
        {
            Assert.Equal(2, Calculadora.Subtrair(4, 2));
        }

        [Fact]
        public void Multiplicar()
        {
            Assert.Equal(8, Calculadora.Multiplicar(4, 2));
        }

        [Fact]
        public void Dividir()
        {
            Assert.Equal(2, Calculadora.Dividir(4, 2));
        }
    }
}