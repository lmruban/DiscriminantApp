using Microsoft.VisualStudio.TestTools.UnitTesting;
using DiscriminantLibrary;
using System;


namespace DiscriminantTests
{
    [TestClass] 
    public class UnitTest1
    {
        [TestMethod] // Первый тест 
        public void Test1()
        {
            DiscriminantClass discr = new DiscriminantClass();
            double result = discr.Calculate(1, 5, 6); 
            Assert.AreEqual(1, result); 
        }

        [TestMethod] // Второй тест неверный специально
        public void Test2()
        {
            DiscriminantClass discr = new DiscriminantClass();
            double result = discr.Calculate(2, 4, 1); 
            Assert.AreEqual(10, result);// правильный 8
        }

        [TestMethod] // Третий тест 
        public void Test3()
        {
            DiscriminantClass discr = new DiscriminantClass();
            double result = discr.Calculate(1, 2, 1); 
            Assert.AreEqual(0, result);
        }

        [TestMethod] // Четвертый тест проверка исключения
        [ExpectedException(typeof(Exception))] // Ждем исключение
        public void Test4()
        {
            DiscriminantClass discr = new DiscriminantClass();
            discr.Calculate(0, 2, 3); // a=0 выбросывает DiscrimException
        }
    }
}