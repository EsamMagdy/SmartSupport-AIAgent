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

-------------------------------------------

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

-------------------------------------------------------

Step 4 — Configure OpenAI
افتح ملف appsettings.json.
{
  "OpenAI": {
    "BaseUrl": "https://api.openai.com/v1/", // رابط واجهة برمجة التطبيقات  
    "Model": "gpt-6.3-astra", // استخدم أحدث نموذج متاح
    "MaxOutputTokens": 1500, // عدد الكلمات المسموح بها في الرد, حد أقصى للـ Output Tokens، ويشمل Reasoning Tokens في النماذج الاستدلالية، وبالتالي ممكن الإجابة الظاهرة تكون أقصر من القيمة دي.
    "TimeoutSeconds": 90 // أقصى مدة هنسمح بيها للـ HTTP Request في التجربة الأولى.
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}

--------------------------------------------------------
Step 5 — Store API Key Securely
بما إن الـ API Key تعتبر Secret، مش هنحطها في appsettings.json.

هنستخدم User Secrets أثناء Development.
dotnet user-secrets init

بعدها:
dotnet user-secrets set "OpenAI:ApiKey" "YOUR_API_KEY"

استبدل YOUR_API_KEY بالمفتاح الخاص بيك على جهازك فقط.

متبعتليش المفتاح هنا، ومتعملوش Commit على GitHub.

---------------------------------------------------------

Step 6 — Create OpenAIOptions.cs

Step 7 — Create ChatRequest.cs & ChatResponse.cs in Contracts folder 

Step 8 — Create Service Interface

Step 9 — Create  OpenAI Service Interface & Implement OpenAI Service

Step 10 — Configure Dependency Injection in Program.cs