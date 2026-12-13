Step 2 — Create Solution
افتح Terminal واكتب:
mkdir SmartSupport

cd SmartSupport

dotnet new sln -n SmartSupport --format sln

بعدها هننشئ ASP.NET Core Web API.
dotnet new webapi \
    -n SmartSupport.Api \
    -f net10.0 \
    --use-controllers \
    --no-openapi

أو لو بتستخدم Windows PowerShell اكتبه في سطر واحد:
dotnet new webapi -n SmartSupport.Api -f net10.0 --use-controllers --no-openapi

ضيف المشروع للـ Solution.
dotnet sln add SmartSupport.Api/SmartSupport.Api.csproj

بعدها:
cd SmartSupport.Api

تقدر تحذف ملفات المثال الافتراضي WeatherForecast لو موجودة.
Step 3 — Project Structure
هنبدأ بمشروع واحد بسيط.
SmartSupport/
│
├── SmartSupport.sln
│
└── SmartSupport.Api/
    │
    ├── Controllers/
    │   └── ChatController.cs
    │
    ├── Contracts/
    │   ├── ChatRequest.cs
    │   └── ChatResponse.cs
    │
    ├── Options/
    │   └── OpenAIOptions.cs
    │
    ├── Services/
    │   ├── IOpenAIService.cs
    │   └── OpenAIService.cs
    │
    ├── Program.cs
    ├── appsettings.json
    └── SmartSupport.Api.csproj