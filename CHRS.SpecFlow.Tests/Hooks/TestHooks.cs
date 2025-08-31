using TechTalk.SpecFlow;

namespace CHRS.SpecFlow.Tests.Hooks
{
    [Binding]
    public sealed class TestHooks
    {
        [BeforeScenario]
        public void BeforeScenario()
        {
            System.Console.WriteLine("=== Iniciando escenario ===");
        }

        [AfterScenario]
        public void AfterScenario()
        {
            System.Console.WriteLine("=== Finalizando escenario ===");
            System.Console.WriteLine("");
        }
    }
}