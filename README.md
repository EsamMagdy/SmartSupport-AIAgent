# SmartSupport — AI Agents with .NET 10

> دليل تأسيس المشروع وتطويره خطوة بخطوة باستخدام ASP.NET Core وGroq وOpenAI وAnthropic Claude.

## Table of Contents

- [1. Project Overview](#1-project-overview)
- [2. Prerequisites](#2-prerequisites)
- [3. Phase 1 — Initial OpenAI Integration](#3-phase-1--initial-openai-integration)
- [4. Phase 2 — Multi-Provider Refactoring](#4-phase-2--multi-provider-refactoring)
- [5. Build and Run — Current Version](#5-build-and-run--current-version)
- [6. Testing — Current Version](#6-testing--current-version)
- [7. Troubleshooting](#7-troubleshooting)
- [8. Design Decisions](#8-design-decisions)
- [9. Roadmap and Progress](#9-roadmap-and-progress)
- [10. How to Continue](#10-how-to-continue)

## 1. Project Overview

SmartSupport هو مشروع تعليمي بيتطور تدريجيًا من Basic Chatbot إلى AI Customer Support Agent قادر على استخدام Tools والتعامل مع بيانات الطلبات والمنتجات وسياسات الشركة.

التصميم الحالي: **One Solution, One ASP.NET Core Web API Project, Multiple AI Providers**. لا نستخدم Clean Architecture أو Microservices في المرحلة الحالية.

| Provider | Integration | الحالة التصميمية |
|---|---|---|
| Groq | Chat Completions API | Implementation موضحة، وهو الاختيار الأول للتجربة |
| OpenAI | Responses API | Implementation موضحة، معطل افتراضيًا |
| Anthropic Claude | Messages API | Planned، غير منفذ بعد |

> هذا الدليل يوثق التصميم والكود المقترح في الشرح، وليس مراجعة فعلية لملفات المشروع على جهازك. نتائج الاختبارات توضيحية، ولم يتم تنفيذ Build أو استدعاء APIs هنا.

## 2. Prerequisites

- .NET 10 SDK (`dotnet --version`).
- Visual Studio أو VS Code أو Rider.
- Postman أو أي HTTP Client.
- Git (اختياري لكنه مفيد لتوثيق كل مرحلة).
- API Key للـ Provider الذي ستستخدمه فقط.

روابط الحصول على المفاتيح: [Groq Console](https://console.groq.com/keys)، [OpenAI Platform](https://platform.openai.com/api-keys)، [Anthropic Console](https://console.anthropic.com/).

## 3. Phase 1 — Initial OpenAI Integration

> **Historical stage:** الخطوات التالية توثق أول نسخة من المشروع قبل الـ Refactoring. لو المشروع موجود بالفعل لا تنشئ Solution جديدة. ولو هدفك تشغيل النسخة الحالية مباشرة، انتقل بعد إنشاء المشروع إلى Phase 2.

### Step 2 — Create Solution

افتح Terminal واكتب:

```powershell
mkdir SmartSupport
cd SmartSupport
dotnet new sln -n SmartSupport --format sln
```

إنشاء ASP.NET Core Web API باستخدام Bash:

```bash
dotnet new webapi \
    -n SmartSupport.Api \
    -f net10.0 \
    --use-controllers \
    --no-openapi
```

أو باستخدام Windows PowerShell:

```powershell
dotnet new webapi -n SmartSupport.Api -f net10.0 --use-controllers --no-openapi
```

ضيف المشروع للـ Solution:

```powershell
dotnet sln add SmartSupport.Api/SmartSupport.Api.csproj
cd SmartSupport.Api
```

تقدر تحذف ملفات المثال الافتراضي `WeatherForecast` لو موجودة.

### Step 3 — Project Structure (Initial Version)

```text
SmartSupport/
├── SmartSupport.sln
└── SmartSupport.Api/
    ├── Controllers/
    │   └── ChatController.cs
    ├── Contracts/
    │   ├── ChatRequest.cs
    │   └── ChatResponse.cs
    ├── Options/
    │   └── OpenAIOptions.cs
    ├── Services/
    │   ├── IOpenAIService.cs
    │   └── OpenAIService.cs
    ├── Program.cs
    ├── appsettings.json
    └── SmartSupport.Api.csproj
```

### Step 4 — Configure OpenAI

الإعدادات التاريخية في `appsettings.json`:

```json
{
  "OpenAI": {
    "BaseUrl": "https://api.openai.com/v1/",
    "Model": "gpt-6.3-astra",
    "MaxOutputTokens": 1500,
    "TimeoutSeconds": 90
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

| Setting | Description |
|---|---|
| BaseUrl | عنوان API |
| Model | اسم الموديل؛ الاسم أعلاه من المثال الأصلي، تحقق من توفره لحسابك قبل الاستخدام |
| MaxOutputTokens | الحد الأقصى للـ Output Tokens وليس عدد الكلمات؛ وقد يشمل Reasoning Tokens حسب الموديل |
| TimeoutSeconds | أقصى مدة لطلب HTTP في التجربة |

### Step 5 — Store API Key Securely

بما إن الـ API Key تعتبر Secret، مش هنحطها في `appsettings.json`.

```powershell
dotnet user-secrets init
dotnet user-secrets set "OpenAI:ApiKey" "YOUR_API_KEY"
```

استبدل القيمة بالمفتاح على جهازك فقط. متعملش Commit للمفتاح على GitHub. الـ User Secrets للتطوير المحلي وليست مخزن أسرار مشفرًا للإنتاج.

> المفتاح `OpenAI:ApiKey` يخص النسخة القديمة. النسخة الحالية تستخدم `AI:OpenAI:ApiKey`.

### Steps 6–11 — Initial Implementation

| Step | المطلوب |
|---|---|
| 6 | Create `OpenAIOptions.cs` باستخدام Options Pattern وDataAnnotations |
| 7 | Create `ChatRequest.cs` & `ChatResponse.cs` in Contracts folder |
| 8 | Create Service Interface `IOpenAIService` |
| 9 | Implement `OpenAIService` باستخدام HttpClient وResponses API |
| 10 | Configure Dependency Injection in Program.cs باستخدام `AddHttpClient` و`ValidateOnStart` |
| 11 | Create Chat Controller in Controllers folder مع `POST /api/chat` |

### Step 12 — Build & Run

داخل Folder المشروع:

```powershell
dotnet restore
dotnet build
dotnet run
```

هيظهر عنوان مشابه للتالي، والـ Port ممكن يختلف عندك:

```text
Now listening on: https://localhost:7201
```

### Step 13 — First Test

افتح Postman:

```http
POST https://localhost:7201/api/chat
Content-Type: application/json
```

```json
{
  "message": "مساء الخير، ممكن تساعدني؟"
}
```

Expected Response (الأعداد افتراضية):

```json
{
  "answer": "مساء النور، أكيد أقدر أساعد حضرتك. ممكن أعرف محتاج مساعدة في إيه؟",
  "model": "gpt-6.3-astra",
  "inputTokens": 105,
  "outputTokens": 42,
  "totalTokens": 147
}
```

### Step 14 — Second Test: Hallucination

```json
{
  "message": "الأوردر رقم 1002 وصل لفين؟"
}
```

Expected Response:

```json
{
  "answer": "للأسف لا أملك حاليًا إمكانية الوصول إلى بيانات الطلبات لمعرفة حالة الطلب رقم 1002.",
  "model": "gpt-6.3-astra",
  "inputTokens": 115,
  "outputTokens": 50,
  "totalTokens": 165
}
```

المفروض تعتبر الإجابة دي نجاحًا في المرحلة الحالية، لأن الموديل معندوش وصول لبيانات الأوردر. التعليمات وحدها مبتضمنش منع Hallucination بنسبة 100%؛ هنعالج ده باستخدام Tools وValidation وEvaluations.

### Step 15 — Third Test: Memory

ابعت الرسالة الأولى:

```json
{"message": "اسمي أحمد ورقم الأوردر بتاعي 1002"}
```

بعدها ابعت Request جديدة:

```json
{"message": "هو اسمي إيه ورقم الأوردر بتاعي كام؟"}
```

الموديل غالبًا مش هيعرف الإجابة. لأننا في كل Request بنبعت `input = message` وبس، بدون Conversation History أو ربط الطلب بسابقه. ده هيفتح لنا موضوع Conversation Memory وContext Management.

## 4. Phase 2 — Multi-Provider Refactoring

### Step 16 — Why Refactor?

الـ Controller القديم يعتمد على `IOpenAIService` مباشرة. لو أضفنا Groq وClaude بنفس الأسلوب، هيتكرر الكود وهتزيد الـ dependencies داخل الـ Controller.

الحل: Common Abstraction (`IAIProvider`) + Provider-specific adapters + Factory + Dependency Injection. هنحتفظ بمشروع واحد بدون Clean Architecture.

```mermaid
flowchart TD
    C[ChatController] --> F[AIProviderFactory]
    F --> I[IAIProvider]
    I --> G[GroqProvider]
    I --> O[OpenAIProvider]
    I -. Planned .-> A[AnthropicProvider]
    G --> GA[Groq API]
    O --> OA[OpenAI API]
    A -.-> AA[Anthropic API]
```

### Step 17 — Current Project Structure

```text
SmartSupport/
├── README.md
├── SmartSupport.sln
└── SmartSupport.Api/
    ├── Controllers/
    │   └── ChatController.cs
    ├── Contracts/
    │   └── ChatRequest.cs
    ├── AI/
    │   ├── Abstractions/
    │   │   └── IAIProvider.cs
    │   ├── Models/
    │   │   ├── AIRequest.cs
    │   │   ├── AIResponse.cs
    │   │   └── AIProviderType.cs
    │   ├── Providers/
    │   │   ├── Groq/
    │   │   │   ├── GroqOptions.cs
    │   │   │   ├── GroqProvider.cs
    │   │   │   └── GroqExtensions.cs
    │   │   ├── OpenAI/
    │   │   │   ├── OpenAIOptions.cs
    │   │   │   ├── OpenAIProvider.cs
    │   │   │   └── OpenAIExtensions.cs
    │   │   └── Anthropic/ (planned)
    │   ├── Routing/
    │   │   ├── IAIProviderFactory.cs
    │   │   └── AIProviderFactory.cs
    │   └── DependencyInjection.cs
    ├── Program.cs
    ├── appsettings.json
    └── SmartSupport.Api.csproj
```

| Component | Responsibility |
|---|---|
| ChatController | استقبال الطلب والتحقق منه وإرجاع النتيجة |
| IAIProvider | Contract موحد لكل Providers |
| AIRequest / AIResponse | Common Models مستقلة عن شكل الـ API الخارجي |
| Provider | تحويل الـ Request وتنفيذ HTTP Call وتحويل الـ Response |
| Options | إعدادات كل Provider والتحقق منها |
| Extensions | تسجيل Options وTyped HttpClient وIAIProvider |
| Factory | اختيار Provider من الـ Providers المسجلة |
| DependencyInjection | تسجيل الـ Providers المفعلة فقط |
| Program.cs | Composition Root وتشغيل التطبيق |

### Step 18 — Create Common AI Models and Interface

كل تعريف في ملف مستقل حسب الـ Structure السابق.

```csharp
// AI/Models/AIProviderType.cs
namespace SmartSupport.Api.AI.Models;
public enum AIProviderType { Groq = 1, OpenAI = 2, Anthropic = 3 }
```

```csharp
// AI/Models/AIRequest.cs
namespace SmartSupport.Api.AI.Models;
public sealed record AIRequest(string Message,
    string? Instructions = null, int MaxOutputTokens = 1500);
```

```csharp
// AI/Models/AIResponse.cs
namespace SmartSupport.Api.AI.Models;
public sealed record AIResponse(string Answer, string Provider,
    string Model, int? InputTokens, int? OutputTokens)
{
    public int? TotalTokens => InputTokens + OutputTokens;
}
```

```csharp
// AI/Abstractions/IAIProvider.cs
using SmartSupport.Api.AI.Models;
namespace SmartSupport.Api.AI.Abstractions;
public interface IAIProvider
{
    AIProviderType Type { get; }
    Task<AIResponse> SendAsync(AIRequest request,
        CancellationToken cancellationToken = default);
}
```

### Step 19 — Configure Enabled Providers

استبدل قسم `OpenAI` القديم بالـ Configuration التالي:

```json
{
  "AI": {
    "Groq": {
      "Enabled": true,
      "BaseUrl": "https://api.groq.com/openai/v1/",
      "Model": "YOUR_GROQ_MODEL",
      "TimeoutSeconds": 90
    },
    "OpenAI": {
      "Enabled": false,
      "BaseUrl": "https://api.openai.com/v1/",
      "Model": "YOUR_OPENAI_MODEL",
      "TimeoutSeconds": 90
    },
    "Anthropic": {
      "Enabled": false,
      "BaseUrl": "https://api.anthropic.com/v1/",
      "Model": "YOUR_CLAUDE_MODEL",
      "TimeoutSeconds": 90
    }
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

استبدل Model placeholder باسم موديل متاح في حسابك. `Enabled` يمنع تسجيل والتحقق من Provider غير مستخدم. لم نضف `DefaultProvider` هنا لأن اختيار الـ Provider حاليًا يتم عبر URL وليس Default Routing.

### Step 20 — Configure User Secrets

داخل `SmartSupport.Api` نفذ `dotnet user-secrets init` فقط لو لم يتم تهيئته بالفعل.

```powershell
dotnet user-secrets set "AI:Groq:ApiKey" "YOUR_GROQ_KEY"
dotnet user-secrets set "AI:Groq:Model" "YOUR_GROQ_MODEL"
```

عند الحاجة إلى OpenAI:

```powershell
dotnet user-secrets set "AI:OpenAI:ApiKey" "YOUR_OPENAI_KEY"
dotnet user-secrets set "AI:OpenAI:Model" "YOUR_OPENAI_MODEL"
```

Anthropic (بعد تنفيذ الـ Provider):

```powershell
dotnet user-secrets set "AI:Anthropic:ApiKey" "YOUR_ANTHROPIC_KEY"
```

لا تضع المفاتيح الحقيقية في README أو Git. لو لم يعد المفتاح القديم مستخدمًا يمكن حذفه محليًا: `dotnet user-secrets remove "OpenAI:ApiKey"`.

### Step 21 — Implement Provider Options, Extensions and Adapters

لكل Provider ثلاثة ملفات: Options, Extensions, Provider. استخدم `IOptions<T>` و`AddHttpClient<TProvider>()` و`ValidateOnStart()` للـ Providers المفعلة فقط.

| Feature | Groq | OpenAI |
|---|---|---|
| Relative endpoint | `chat/completions` | `responses` |
| Authentication | Bearer token | Bearer token |
| Input | `messages` | `input` + `instructions` |
| Token limit | `max_completion_tokens` | `max_output_tokens` |
| Response text | `choices[0].message.content` | `output` message content of type `output_text` |
| Usage | `prompt_tokens`, `completion_tokens` | `input_tokens`, `output_tokens` |

الـ Provider مسؤول عن التحقق من نجاح HTTP Response، قراءة JSON، معالجة الرد غير المكتمل، وتحويل النتيجة إلى AIResponse. لا تضع هذه التفاصيل في Controller.

مثال تسجيل Groq (نفس النمط لـ OpenAI مع تبديل النوع والقيم):

```csharp
using System.Net.Http.Headers;
using Microsoft.Extensions.Options;
using SmartSupport.Api.AI.Abstractions;
namespace SmartSupport.Api.AI.Providers.Groq;

public static class GroqExtensions
{
    public static IServiceCollection AddGroqProvider(this IServiceCollection services)
    {
        services.AddOptions<GroqOptions>()
            .BindConfiguration(GroqOptions.SectionName)
            .ValidateDataAnnotations()
            .Validate(o => o.BaseUrl == "https://api.groq.com/openai/v1/",
                "Invalid Groq base URL.")
            .ValidateOnStart();

        services.AddHttpClient<GroqProvider>((sp, client) =>
        {
            var options = sp.GetRequiredService<IOptions<GroqOptions>>().Value;
            client.BaseAddress = new Uri(options.BaseUrl);
            client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", options.ApiKey);
        });
        services.AddTransient<IAIProvider>(sp => sp.GetRequiredService<GroqProvider>());
        return services;
    }
}
```

> لا تسجل الـ Typed Client مرة ثانية بطريقة تتجاوز إعدادات HttpClient. حافظ على التعليمات التي تمنع اختلاق بيانات الطلبات؛ لا تعتمد عليها وحدها لضمان صحة الإجابات.

### Step 22 — Create AIProviderFactory

```csharp
using SmartSupport.Api.AI.Abstractions;
using SmartSupport.Api.AI.Models;
namespace SmartSupport.Api.AI.Routing;

public interface IAIProviderFactory
{
    IAIProvider GetProvider(AIProviderType type);
    bool IsAvailable(AIProviderType type);
    IReadOnlyCollection<AIProviderType> GetAvailableProviders();
}
```

```csharp
using SmartSupport.Api.AI.Abstractions;
using SmartSupport.Api.AI.Models;
namespace SmartSupport.Api.AI.Routing;

public sealed class AIProviderFactory : IAIProviderFactory
{
    private readonly IReadOnlyDictionary<AIProviderType, IAIProvider> _providers;
    public AIProviderFactory(IEnumerable<IAIProvider> providers)
    {
        _providers = providers.ToDictionary(p => p.Type);
    }
    public IAIProvider GetProvider(AIProviderType type) =>
        _providers.TryGetValue(type, out var provider) ? provider :
            throw new NotSupportedException($"AI provider '{type}' is unavailable.");
    public bool IsAvailable(AIProviderType type) => _providers.ContainsKey(type);
    public IReadOnlyCollection<AIProviderType> GetAvailableProviders() =>
        _providers.Keys.ToArray();
}
```

### Step 23 — Register Providers

`AI/DependencyInjection.cs`:

```csharp
using SmartSupport.Api.AI.Providers.Groq;
using SmartSupport.Api.AI.Providers.OpenAI;
using SmartSupport.Api.AI.Routing;
namespace SmartSupport.Api.AI;

public static class DependencyInjection
{
    public static IServiceCollection AddAIProviders(this IServiceCollection services,
        IConfiguration configuration)
    {
        if (configuration.GetValue<bool>("AI:Groq:Enabled"))
            services.AddGroqProvider();
        if (configuration.GetValue<bool>("AI:OpenAI:Enabled"))
            services.AddOpenAIProvider();
        if (configuration.GetValue<bool>("AI:Anthropic:Enabled"))
            throw new NotSupportedException("Anthropic provider is not implemented yet.");
        services.AddScoped<IAIProviderFactory, AIProviderFactory>();
        return services;
    }
}
```

### Step 24 — Refactor Program.cs

```csharp
using SmartSupport.Api.AI;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddAIProviders(builder.Configuration);
var app = builder.Build();
app.UseExceptionHandler();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
```

احذف التسجيل القديم المباشر لـ `IOpenAIService` و`OpenAIOptions` من Program.cs بعد نقل التسجيل إلى OpenAIExtensions.

### Step 25 — Update ChatController

```csharp
using Microsoft.AspNetCore.Mvc;
using SmartSupport.Api.AI.Models;
using SmartSupport.Api.AI.Routing;
using SmartSupport.Api.Contracts;
namespace SmartSupport.Api.Controllers;

[ApiController]
[Route("api/chat")]
public sealed class ChatController(IAIProviderFactory factory) : ControllerBase
{
    [HttpPost("{provider}")]
    public async Task<ActionResult<AIResponse>> Chat(
        [FromRoute] AIProviderType provider,
        [FromBody] ChatRequest request,
        CancellationToken cancellationToken)
    {
        if (!Enum.IsDefined(provider)) return BadRequest("Invalid AI provider.");
        if (!factory.IsAvailable(provider))
            return Problem(title: "AI provider is unavailable.", statusCode: 503);
        try
        {
            return Ok(await factory.GetProvider(provider).SendAsync(
                new AIRequest(request.Message), cancellationToken));
        }
        catch (HttpRequestException)
        {
            return Problem(title: "AI provider request failed.", statusCode: 502);
        }
        catch (InvalidDataException)
        {
            return Problem(title: "Invalid AI provider response.", statusCode: 502);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return Problem(title: "AI provider timeout.", statusCode: 504);
        }
    }

    [HttpGet("providers")]
    public IActionResult GetProviders() =>
        Ok(factory.GetAvailableProviders().Select(p => p.ToString()));
}
```

احتفظ بـ ChatRequest مع `[Required]` و`[StringLength(4000, MinimumLength = 1)]`.

### Step 26 — Remove Obsolete Files

بعد التأكد أن الملفات غير مستخدمة وأن الكود الجديد موجود:

| Old file | Action |
|---|---|
| Options/OpenAIOptions.cs | Move to AI/Providers/OpenAI and update namespace |
| Services/OpenAIService.cs | Move and refactor to OpenAIProvider |
| Services/IOpenAIService.cs | Remove after checking references |
| Contracts/ChatResponse.cs | Remove if unused; replaced by AIResponse |
| Contracts/ChatRequest.cs | Keep |

## 5. Build and Run — Current Version

من داخل `SmartSupport.Api`:

```powershell
dotnet restore
dotnet build
dotnet run
```

استخدم عنوان `Now listening on` الفعلي في Terminal. مثال محلي: `http://localhost:5156`.

لو بتبدأ من Git repository موجود، لا تنشئ Solution مرة أخرى؛ افتح المشروع الموجود واستعد الـ packages واضبط User Secrets الخاصة بجهازك.

## 6. Testing — Current Version

### Test 1 — List providers

```http
GET http://localhost:5156/api/chat/providers
```

Expected: `["Groq"]` لو Groq فقط مفعّل.

### Test 2 — Send a message

```http
POST http://localhost:5156/api/chat/Groq
Content-Type: application/json
```

```json
{"message":"مساء الخير، ممكن تساعدني؟"}
```

Expected response (illustrative):

```json
{
  "answer": "مساء النور، أقدر أساعدك.",
  "provider": "Groq",
  "model": "YOUR_GROQ_MODEL",
  "inputTokens": 50,
  "outputTokens": 20,
  "totalTokens": 70
}
```

### Test 3 — Error Cases

| Request / Condition | Expected |
|---|---|
| POST /api/chat/OpenAI while disabled | 503 |
| POST /api/chat/Google | 400 |
| Empty message | 400 |
| Upstream non-success HTTP response | 502 with current controller |
| Provider timeout | 504 |
| Missing API key for enabled provider | Startup validation failure |

### Test 4 — Repeat Hallucination and Memory Tests

كرر اختبارات Phase 1 باستخدام `POST /api/chat/Groq`. لا تتوقع معرفة حالة الأوردر أو تذكر رسالة سابقة بدون Tools أو Conversation History. لو اخترع الموديل بيانات، سجّل الاختبار كحالة فشل.

```mermaid
sequenceDiagram
    actor Client
    participant Controller
    participant Factory
    participant GroqProvider
    participant GroqAPI
    Client->>Controller: POST /api/chat/Groq
    Controller->>Factory: GetProvider(Groq)
    Factory-->>Controller: IAIProvider
    Controller->>GroqProvider: SendAsync(AIRequest)
    GroqProvider->>GroqAPI: POST chat/completions
    GroqAPI-->>GroqProvider: JSON
    GroqProvider-->>Controller: AIResponse
    Controller-->>Client: 200 OK
```

## 7. Troubleshooting

| Problem | What to check |
|---|---|
| HTTP 401 from provider | API Key and authentication header |
| HTTP 429 from provider | Rate limit, quota, credits or billing; inspect provider error details securely |
| Model not found | Verify exact model ID and account access |
| OptionsValidationException | Enabled provider configuration and matching User Secrets section |
| HTTPS redirection warning | Check launchSettings.json and HTTPS profile; use the actual local address; configure HTTPS properly for deployment |
| 404 on /api/chat | Current route requires provider: /api/chat/Groq |
| 503 on /api/chat/OpenAI | Provider disabled |
| No providers listed | Check AI:*:Enabled settings |

لا تطبع API keys أو customer messages الحساسة في Logs. الـ Controller الحالي يحول أخطاء HTTP الخارجية إلى 502؛ لاحقًا هنضيف Error Mapping أدق لـ 429 وغيرها.

## 8. Design Decisions

| Decision | Why |
|---|---|
| One Solution / One Project | بساطة التعلم والتشغيل |
| Custom IAIProvider | فهم الـ internals قبل استخدام Microsoft.Extensions.AI |
| Strategy + Adapter | فصل تنفيذ وتحويل بيانات كل Provider |
| Factory | اختيار Provider وقت تنفيذ الطلب |
| Options + Typed HttpClient | فصل Configuration وإدارة HTTP handlers |
| Enabled + ValidateOnStart | Fail fast فقط للـ Providers المستخدمة |
| No Clean Architecture yet | تأجيل التعقيد حتى تظهر الحاجة |
| Explicit provider route | مناسب للتعلم ومقارنة النتائج؛ ليس سياسة Production نهائية |

## 9. Roadmap and Progress

العلامات التالية تفرق بين ما تم شرحه وما لم يتم التحقق من تشغيله:

- [x] Initial OpenAI project setup documented.
- [x] Multi-provider structure and refactoring documented.
- [x] Groq and OpenAI adapter design explained in course.
- [ ] Verify local build and Groq live request.
- [ ] Verify OpenAI live request when credentials are available.
- [ ] Implement Anthropic Claude adapter.
- [ ] Add default provider routing, capability checks and model selection.
- [ ] Prompt Engineering and Structured Outputs.
- [ ] Streaming.
- [ ] Function Calling, Tools and Agent Loop.
- [ ] Database integration and business authorization.
- [ ] Conversation Memory and Context Engineering.
- [ ] RAG, Embeddings and MCP.
- [ ] Microsoft.Extensions.AI and Agent Framework.
- [ ] Retry, Circuit Breaker, controlled fallback and cost tracking.
- [ ] Authentication, Rate Limiting, Observability and Tests.
- [ ] Docker and production deployment.

## 10. How to Continue

**Current checkpoint:** Phase 2 — Multi-Provider Refactoring. الخطوة القادمة هي التأكد من نجاح Groq فعليًا، ثم إكمال Anthropic Claude.

عند الرجوع للمشروع بعد فترة:

1. اقرأ Project Overview وCurrent Project Structure.
2. راجع `appsettings.json` والـ User Secrets للـ Provider المطلوب.
3. نفذ Build ثم Run.
4. اختبر `GET /api/chat/providers` ثم `POST /api/chat/Groq`.
5. راجع Roadmap وكمل أول مهمة غير مكتملة.
6. بعد كل درس، حدث README بالملفات الجديدة والإعدادات والاختبارات الفعلية والقيود والـ Next Step. احتفظ بتاريخ المراحل السابقة ولا تخلط بين الـ Expected والـ Actual results.

> README دليل للمشروع وليس بديلًا عن ملفات المصدر. بعض الـ implementations الكاملة موجودة في شرح الكورس وليست مكررة بالكامل هنا. الـ API الحالية للتطوير المحلي وليست جاهزة للنشر العام. لا تنشرها قبل إضافة Authentication وAuthorization وRate Limiting وحماية البيانات وإدارة الأسرار واختبارات التشغيل.
