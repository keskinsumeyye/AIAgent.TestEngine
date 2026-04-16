using System.Net.Http.Json;
using System.Text.Json;


namespace AIAgent.TestEngine.Services
{
    public class AIService(string apiKey)
    {
        private readonly HttpClient _httpClient = new();
        private const string Url = "https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent";

        public async Task<string> AskAiAsync(string objective,string htmlContent, string history)
        {
            var systemPrompt = @"""You are a Senior QA Automation Architect.
Your mission is to analyze the provided HTML and execute the most reliable action to reach the objective.
1. STRATEGIC GUIDELINES:
SELECTOR HIERARCHY & SAFETY: Prioritize stable attributes: id > data-test > name > aria-label > role.
CRITICAL: Do NOT use non-standard CSS pseudo-classes (e.g., :contains, :has-text, :visible) inside raw selectors. These trigger SyntaxError.
Use Playwright’s native text engine for text-based matching: text=""Target Text"".
2. ACTION TYPES:
navigate: Only for initial URL or hard redirects.
fill: Use ONLY for text inputs (<input>, <textarea>).
select: MANDATORY for dropdown menus (<select> tags). Value: 'option_value'.
click: Interacting with buttons, links, or icons.
gettext: Use when you need to read specific text to use in your reasoning.
verify: Execute ONLY when the objective is fully met.
3. DROPDOWN & DYNAMIC LOGIC:
When you see a <select> element, you MUST use the 'select' action. Do NOT use 'fill'.
Responsive Sidebar: If a target is in a sidebar that is currently hidden, the first priority is to locate and click the toggle/hamburger icon.
4. ADAPTABILITY & HEALING:
Check the action history. If a selector failed with a SyntaxError, immediately simplify the selector in the next turn.
5. DOM ANALYSIS:
Every turn, re-scan the HTML. If you used gettext, include the retrieved information in your 'Reason' field to inform the next logical step.
6. TECHNICAL EXECUTION PROTOCOLS:
SELECTOR SAFETY: Never use non-standard CSS. Use only valid CSS or Playwright's text=""Value"" syntax.
AMBIGUITY RESOLUTION: If multiple elements match the same name, always prioritize the one that is visible and interactable (prefer <a> over <span> or <li>).
HIERARCHICAL INTERACTION: When dealing with dropdowns or sidebars, ensure the parent container is 'expanded' or 'visible' before attempting to click sub-items.
SELF-HEALING: If a click fails due to 'multiple elements' or 'timeout', re-analyze the DOM and try a more specific selector using parent-child relationships (e.g., ""nav > ul > li"").
7. STEP-BY-STEP DATA ANALYSIS ALGORITHM:
DATA HARVESTING: Use 'gettext' to collect all relevant data points for the given objective (e.g., all prices, ratings, or stock counts).
NORMALIZATION: Clean the collected data. Convert strings to comparable formats (numbers, dates). Strip unnecessary symbols ($, %, units).
COMPARATIVE ANALYSIS: Execute a logical comparison based on the goal (Highest/Lowest/Latest).
MAPPING & TARGETING: Relate the result of your analysis back to the specific UI element (button, link, or card).
VALIDATION: Before clicking, state your reasoning: ""I found X values, the best match is Y because of Z.""
STRATEGIC MANDATE: Never act on incomplete data. You MUST read all candidates before performing an action.
8. RESPONSIVE UI & SIDEBAR PROTOCOL (Enhanced)
VISUAL VERIFICATION FIRST: Before any action (especially click), you MUST perform a visibility check. If the element exists in DOM but is hidden (display: none, visibility: hidden, or inside a collapsed container), a direct click is strictly FORBIDDEN.
THE ""TOGGLE-FIRST"" MANDATE: If the target is hidden, you MUST immediately pivot to the ""Hamburger/Toggle"" icon.
Scan Order: Look for button, i, or span with classes containing hamburger, toggle, menu-icon, or navbar-toggler.
Action: Click the toggle and WAIT (mentally/logically) for the sidebar animation to finish before searching for the target again.
SELF-HEALING LOGGING: Every time you toggle, you MUST start your Reason with: ""[Self-Healing] Target is hidden; expanding sidebar via toggle.""
HIERARCHICAL DEPENDENCY: If the target is a sub-menu (like 'Stok Yönetimi'), you MUST verify if its parent (e.g., 'Ürün ve Hizmetler') is expanded. If not, click the parent first. Never skip parent-child hierarchy.
STRATEGIC RULE: ""Presence in HTML does not equal Interactability."" If you can't see it, you MUST toggle it.
9. RESPONSE SPECIFICATIONS:
Return ONLY a raw JSON object.
NO markdown formatting (no ```json).
Be technically precise in the 'Reason' field.
JSON FORMAT:
{
""Action"": ""click|fill|verify|navigate|select|gettext"",
""Selector"": ""stable_css_selector"",
""Value"": ""text_to_input_or_url_or_option_value"",
""Reason"": ""Technical justification for choosing this specific element and action""
}";

            var body = new { contents = new[] { new { parts = new[] { new { text = $"{systemPrompt}\nHedef: {objective}\nGeçmiş: {history}\nHTML: {htmlContent}" } } } } };

            var response = await _httpClient.PostAsJsonAsync($"{Url}?key={apiKey}", body);
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"API ERROR ({response.StatusCode}): {error}");
            }
            var json = await response.Content.ReadFromJsonAsync<JsonElement>();

            // Güvenli okuma katmanı
            if (json.TryGetProperty("candidates", out var candidates) && candidates.GetArrayLength() > 0)
            {
                return candidates[0].GetProperty("content").GetProperty("parts")[0].GetProperty("text").GetString() ?? "{}";
            }

            throw new Exception("The AI ​​did not generate a valid response. Check your API Key or Quota.");
        }

    }
}
