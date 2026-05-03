using ConsoleApp1;

namespace TestProject1
{
    public class ConverterTests
    {
        [TestCase(200)]
        [TestCase(300)]
        [TestCase((float)100.71)]
        public void XGreater100p6(float x)
        {
            int result = Converter.Do(x);

            Assert.That(result, Is.EqualTo(1000));
        }

        [TestCase((float)0.1)]
        [TestCase((float)90)]
        [TestCase((float)100.6)]
        public void XGreater0AndLess100p7(float x)
        {
            int result = Converter.Do(x);

            Assert.That(result, Is.EqualTo((int)x));
        }

        [Test]
        public void XIs0()
        {
            var result = Assert.Throws<ArgumentException>(() => Converter.Do(0));

            Assert.That(result.Message, Is.EqualTo("Число не может быть 0"));
        }

        [TestCase((float)-0.1)]
        [TestCase((float)-20)]
        [TestCase((float)-30.5)]
        public void XGreaterN30p4AndLess0(float x)
        {
            int result = Converter.Do(x);

            Assert.That(result, Is.EqualTo((int)x - 5));
        }

        [TestCase((float)-30.6)]
        [TestCase((float)-100)]
        [TestCase((float)-2000)]
        public void XLessN30p5(float x)
        {
            int result = Converter.Do(x);

            Assert.That(result, Is.EqualTo(-2000));
        }
    }
}