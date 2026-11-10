using NUnit.Framework;

namespace Chisel.Import.Source.VPKTools.Tests
{
    [TestFixture]
    public sealed class VPKToolsTypeTests
    {
        // Every type in the package loads, on every scripting runtime
        [Test]
        public void EveryType_Loads()
        {
            Assert.DoesNotThrow(() => typeof(VTF).Assembly.GetTypes());
        }
    }
}
