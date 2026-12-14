using Microsoft.Extensions.Options;
using SmartSupport.Api.AI.Abstractions;
using SmartSupport.Api.AI.Models;
using System.Text.Json;

namespace SmartSupport.Api.AI.Providers.OpenAI;

public sealed class OpenAIProvider(
    HttpClient httpClient,
    IOptions<OpenAIOptions> options,
    ILogger<OpenAIProvider> logger) : IAIProvider
{
    private readonly OpenAIOptions _options = options.Value;

    public AIProviderType Type => AIProviderType.OpenAI;

    public async Task<AIResponse> SendAsync(
        AIRequest request,
        CancellationToken cancellationToken = default)
    {
        var payload = new
        {
            // القيمة اللي هتتبعت هي: gpt-6.3-astra
            model = _options.Model,

            // تعليمات واضحة للـ AI عشان يرد بطريقة مناسبة
            // هنا بنحدد شخصية الموديل ودوره والقيود المطلوبة منه.
            // لازم يكون مساعد دعم عملاء محترف وواضح ومفيد.
            instructions = request.Instructions ??
                "You are a helpful customer support assistant.",

            //  الرسالة اللي المستخدم بعتها للـ AI
            // لازم تكون واضحة ومباشرة عشان الموديل يقدر يفهمها كويس.
            // دي رسالة العميل.
            input = request.Message,

            // بنحدد مستوى الجهد اللي الموديل هيبذله عشان يجاوب
            // ممكن يكون
            //  - low =>  يعني الموديل هيبذل مجهود قليل عشان يجاوب, لو المحادة بسيطة ومباشرة, عشان نضمن ردود سريعة وفعالة من الموديل
            //  - medium => يعني الموديل هيبذل مجهود متوسط عشان يجاوب, لو المحادثة محتاجة شوية تفكير وتحليل, عشان نضمن ردود دقيقة ومفيدة من الموديل
            //  - high => يعني الموديل هيبذل مجهود كبير عشان يجاوب, لو المحادثة محتاجة تفكير عميق وتحليل شامل, عشان نضمن ردود شاملة ومفصلة من الموديل
            //  - xhigh => يعني الموديل هيبذل مجهود كبير جدا عشان يجاوب, لو المحادثة محتاجة تفكير عميق وتحليل شامل, عشان نضمن ردود شاملة ومفصلة من الموديل
            //  - max => يعني الموديل هيبذل أقصى مجهود ممكن عشان يجاوب, لو المحادثة محتاجة تفكير عميق وتحليل شامل, عشان نضمن ردود شاملة ومفصلة من الموديل
            reasoning = new
            {
                effort = "low"
            },

            // بنحدد أقصى عدد من الرموز اللي الموديل ممكن يولدها في الرد    
            // لازم يكون أقل من أو يساوي القيمة اللي حددناها في MaxOutputTokens
            max_output_tokens = request.MaxOutputTokens,

            // بنحدد إننا مش عايزين الموديل يخزن أي حاجة من المحادثة دي في قاعدة بياناته
            // ده مهم عشان نحافظ على خصوصية بيانات العملاء
            store = false
        };

        // بنبعت الطلب للـ OpenAI API
        // الـ HTTP Request الفعلي هيروح إلى: POST https://api.openai.com/v1/responses
        // بـ Headers مشابهة للتالي:
        //  Authorization: Bearer YOUR_API_KEY
        //  Content - Type: application / json
        using var response =
            await httpClient.PostAsJsonAsync(
                "responses",
                payload,
                cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            logger.LogWarning(
                "OpenAI request failed. StatusCode: {StatusCode}",
                (int)response.StatusCode);

            response.EnsureSuccessStatusCode();
        }

        // بنقرأ الرد من الـ OpenAI API
        // الرد بيكون في شكل JSON, وبيحتوي على معلومات زي:
        //  - status: حالة الرد, ممكن تكون "completed" لو الموديل خلص الرد, أو "in_progress" لو لسه بيولد الرد  
        //  - model: اسم الموديل اللي استخدمه للرد   
        //  - output: مصفوفة من العناصر اللي الموديل ولدها, كل عنصر ممكن يكون رسالة أو صورة أو غيره,can be Reasoning Items or Messages or Function Calls.
        //  - usage: معلومات عن عدد الرموز اللي استخدمها الموديل في الرد, زي input_tokens, output_tokens, total_tokens
        await using var stream =
            await response.Content.ReadAsStreamAsync(
                cancellationToken);

        // بنستخدم JsonDocument عشان نحلل الرد ونستخرج المعلومات المهمة منه
        using var document =
            await JsonDocument.ParseAsync(
                stream,
                cancellationToken: cancellationToken);

        // بنجيب الجذر من الـ JSON
        var root = document.RootElement;

        // بنجيب حالة الرد من الـ JSON
        if (root.GetProperty("status").GetString()
            != "completed")
        {
            throw new InvalidDataException(
                "OpenAI response was not completed.");
        }

        // بنستخرج النص اللي الموديل ولدها من الـ JSON
        // بنمر على مصفوفة output ونجيب كل العناصر اللي نوعها message وبعدين نجيب كل المحتوى اللي نوعه output_text وبنجمع النصوص دي كلها في نص واحد
        var answer = ExtractOutputText(root);

        // بنستخرج معلومات الاستخدام من الـ JSON
        var usage = root.GetProperty("usage");

        // بننشئ كائن ChatResponse عشان نرجعه للـ API Controller
        return new AIResponse(
            Answer: answer,
            Provider: Type.ToString(),

            Model: root.GetProperty("model").GetString()
                ?? _options.Model,

            InputTokens: usage
                .GetProperty("input_tokens")
                .GetInt32(),

            OutputTokens: usage
                .GetProperty("output_tokens")
                .GetInt32());
    }

    // بنستخرج النصوص اللي الموديل ولدها من الـ JSON
    // بنمر على مصفوفة output ونجيب كل العناصر اللي نوعها message وبعدين نجيب كل المحتوى اللي نوعه output_text وبنجمع النصوص دي كلها في نص واحد
    // لو مفيش نصوص, بنرمي استثناء عشان نعرف إن الموديل مردش بحاجة مفيدة
    private static string ExtractOutputText(
        JsonElement root)
    {
        var texts = new List<string>();

        foreach (var item in root
            .GetProperty("output")
            .EnumerateArray())
        {
            if (item.GetProperty("type").GetString()
                != "message")
            {
                continue;
            }

            foreach (var content in item
                .GetProperty("content")
                .EnumerateArray())
            {
                if (content.GetProperty("type").GetString()
                    != "output_text")
                {
                    continue;
                }

                var text = content
                    .GetProperty("text")
                    .GetString();

                if (!string.IsNullOrWhiteSpace(text))
                {
                    texts.Add(text);
                }
            }
        }

        if (texts.Count == 0)
        {
            throw new InvalidDataException(
                "OpenAI returned no usable text.");
        }

        return string.Join(
            Environment.NewLine,
            texts);
    }
}