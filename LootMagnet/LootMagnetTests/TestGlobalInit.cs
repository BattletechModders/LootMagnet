using LootMagnet;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LootMagnetTests
{
    [TestClass]
    public static class TestGlobalInit
    {
        [AssemblyInitialize]
        public static void TestInitialize(TestContext testContext)
        {
            Mod.Config = new ModConfig();
        }

        [AssemblyCleanup]
        public static void TearDown()
        {

        }
    }
}
