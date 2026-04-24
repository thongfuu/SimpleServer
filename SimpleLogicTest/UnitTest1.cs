using SimpleLogic;

namespace SimpleLogicTest
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void Test1()
        {
            var domain = new DomainLogic(MyConfig.ConnStr);

            domain.AddTable(11);
            var table = domain.GetTable(11);
            domain.DeleteTable(11);

            Assert.That(table.Id, Is.EqualTo(11));
        }
    }
}