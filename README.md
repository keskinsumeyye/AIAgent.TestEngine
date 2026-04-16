# AIAgent.TestEngine
## AI-Powered Self-Healing Test Engine 
This project is a lightweight C# .NET based test automation engine that leverages Google Gemini AI to create "self-healing" or "intelligent" test scripts. It focuses on modern software quality engineering practices like microservices architecture and secure configuration management.

### Key Features
AI Integration: Uses Gemini Pro API to analyze test failures or dynamic element changes.
Secure Config: Sensitive data is managed via Environment Variables, keeping API keys out of source control.
Clean Architecture: Organized with Services and Models for high maintainability.
Microservices Ready: Designed to be integrated into broader automated testing pipelines.

### Installation & Setup
#### Clone the repo:
``` Bash
git clone https://github.com/keskinsumeyye/AIAgent.TestEngine.git
```
#### Set Environment Variable:

To keep the API key secure, this project reads the key from your system's environment variables.
#### Windows (PowerShell):
```PowerShell
[System.Environment]::SetEnvironmentVariable('GEMINI_API_KEY', 'your_actual_api_key_here', 'User')
```
Note: Please restart your IDE (Visual Studio) after setting the variable.

#### Restore Packages:

``` Bash
dotnet restore
```
