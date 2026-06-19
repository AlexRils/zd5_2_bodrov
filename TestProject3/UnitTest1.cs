using NUnit.Framework;

using zd4_bodrov; 

namespace TestProject3
{
    [TestFixture]
    public class Tests
    {
        
        private Classtest classtest;

        [SetUp]
        public void Setup()
        {
            classtest = new Classtest();
        }


        [Test]
        public void Test1()
        {
            string result = classtest.CheckLogin("user", "12345");
            Assert.AreEqual("ОК", result);
        }

        [Test]
        public void Test2()
        {
            string result = classtest.CheckLogin("", "123");
            Assert.AreEqual("заполните поля", result);
        }

        [Test]
        public void Test3()
        {
            string result = classtest.CheckLogin("user", "");
            Assert.AreEqual("заполните поля", result);
        }

        [Test]
        public void Test4()
        {
            string result = classtest.CheckLogin("   ", "123");
            Assert.AreEqual("заполните поля", result);
        }


        [Test]
        public void Test5()
        {
            string result = classtest.CheckCredit("", "12", 0);
            Assert.AreEqual("Введите сумму кредита", result);
        }

        [Test]
        public void Test6()
        {
            string result = classtest.CheckCredit("abc", "12", 0);
            Assert.AreEqual("Введите сумму кредита", result);
        }

        [Test]
        public void Test7()
        {
            string result = classtest.CheckCredit("100000", "", 0);
            Assert.AreEqual("Введите срок кредита", result);
        }

        [Test]
        public void Test8()
        {
            string result = classtest.CheckCredit("100000", "xyz", 0);
            Assert.AreEqual("Введите срок кредита", result);
        }

        [Test]
        public void Test9()
        {
            string result = classtest.CheckCredit("30000000", "12", 0);
            Assert.AreEqual("Не много тебе?", result);
        }

        [Test]
        public void Test10()
        {
            string result = classtest.CheckCredit("500000", "360", 0);
            Assert.AreEqual("Слишком долий срок", result);
        }

        [Test]
        public void Test11()
        {
            string result = classtest.CheckCredit("500000", "24", -1);
            Assert.AreEqual("Введите тип ", result);
        }

        [Test]
        public void Test12()
        {
            string result = classtest.CheckCredit("500000", "24", 0);
            Assert.AreEqual("ОК", result);
        }
    }
}