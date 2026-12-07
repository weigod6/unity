using NUnit.Framework;
namespace GiantMoment.Tests
{
    public sealed class CoreRulesTests
    {
        [Test]
        public void SharedCoreContract()
        {
            int count=0;CoreChecks.Run((name,ok)=>{count++;Assert.That(ok,Is.True,name);});
            Assert.That(count,Is.GreaterThanOrEqualTo(40));
        }
    }
}
