using AIAgent.TestEngine.Models;
using Microsoft.Playwright;
using System;
using System.Threading.Tasks;

namespace AIAgent.TestEngine.Services
{
    public class StepExecutor(IPage page)
    {
        public async Task ExecuteStepAsync(TestStep step)
        {
            if (step == null || string.IsNullOrEmpty(step.Action)) return;

            string action = step.Action.ToLower().Trim();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"[Executor]: {action.ToUpper()} -> {step.Selector} {step.Value}");
            Console.ResetColor();

            try
            {
                switch (action)
                {
                    case "navigate":
                        await page.GotoAsync(step.Value);
                        break;
                    case "click":
                        await page.ClickAsync(step.Selector, new PageClickOptions { Timeout = 5000 });
                        break;
                    case "fill":
                        await page.FillAsync(step.Selector, step.Value, new PageFillOptions { Timeout = 5000 });
                        break;                
                    case "select":
                        await page.SelectOptionAsync(step.Selector, new[] { step.Value });
                        break;
                    case "gettext":                     
                        var textValue = await page.InnerTextAsync(step.Selector);
                        Console.WriteLine($"[Executor]: GETTEXT -> '{textValue}' from {step.Selector}");
                        step.Value = textValue;
                        break;
                    case "verify":
                        Console.WriteLine($"[Verify Action]: {step.Value}");
                        break;
                    default:
                        Console.WriteLine($"[Warning]: Unidentified action: {step.Action}");
                        break;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"The operation failed: {step.Action} -> {ex.Message}");
            }
        }
    }
}