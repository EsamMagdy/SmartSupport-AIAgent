using Microsoft.Extensions.Options;
using SmartSupport.Api.AI;
using SmartSupport.Api.Options;
using SmartSupport.Api.Services;
using System.Net.Http.Headers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddAIProviders(builder.Configuration);


// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddProblemDetails();

// Add OpenAIOptions configuration and validation
// هنا بنضيف إعدادات OpenAIOptions ونربطها بالـ appsettings.json
// بنستخدم DataAnnotations عشان نتحقق من صحة القيم
// بنضيف تحقق إضافي عشان نتأكد إن الـ BaseUrl صحيح
// لازم نستخدم IOptions<OpenAIOptions> عشان ناخد القيم من appsettings.json
// ValidateOnStart => تخيل إنك نسيت تضيف API Key.
//   هل الأفضل إن التطبيق يشتغل ويكتشف المشكلة لما أول عميل يبعت رسالة؟
//   ولا يكتشف المشكلة أثناء Startup؟
//   في الحالة دي إحنا عاوزين نكتشف Configuration Errors بدري.
//   وده تطبيق لمفهوم: Fail Fast
//builder.Services
//    .AddOptions<OpenAIOptions>()
//    .BindConfiguration(OpenAIOptions.SectionName)
//    .ValidateDataAnnotations()
//    .Validate(
//        options =>
//            options.BaseUrl == "https://api.openai.com/v1/",
//        "Invalid OpenAI base URL.")
//    .ValidateOnStart();

// Add OpenAIService with HttpClient configuration
// هنا بنضيف خدمة OpenAIService ونضبط HttpClient بتاعها
// بنحدد الـ BaseUrl و Timeout و Authorization Header باستخدام ApiKey
// لازم نستخدم IOptions<OpenAIOptions> عشان ناخد القيم من appsettings.json
// لازم نستخدم ILogger<OpenAIService> عشان نسجل أي أخطاء أو تحذيرات
//builder.Services.AddHttpClient<
//    IOpenAIService,
//    OpenAIService>((serviceProvider, client) =>
//    {
//        var options = serviceProvider
//            .GetRequiredService<IOptions<OpenAIOptions>>()
//            .Value;

//        client.BaseAddress = new Uri(options.BaseUrl);

//        client.Timeout = TimeSpan.FromSeconds(
//            options.TimeoutSeconds);

//        client.DefaultRequestHeaders.Authorization =
//            new AuthenticationHeaderValue(
//                "Bearer",
//                options.ApiKey);
//    });

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
