using System.Text;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using SKWebChatBot.Data;
using UglyToad.PdfPig;
using UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor;

namespace SKWebChatBot.Services;

public class SemanticKernelService
{
    private readonly Kernel _kernel;

    public SemanticKernelService(IConfiguration configuration)
    {
        string apiKey = configuration["SemanticKernel:ApiKey"] ?? throw new ArgumentNullException("SemanticKernel:ApiKey", "API key cannot be null.");
        string endpoint = configuration["SemanticKernel:Endpoint"] ?? throw new ArgumentNullException("SemanticKernel:Endpoint", "Endpoint cannot be null.");
        string deploymentName = configuration["SemanticKernel:DeploymentName"] ?? throw new ArgumentNullException("SemanticKernel:DeploymentName", "Deployment name cannot be null.");

        var builder = Kernel.CreateBuilder();
        builder.AddAzureOpenAIChatCompletion(
            deploymentName: deploymentName,
            endpoint: endpoint,
            apiKey: apiKey
        );
        _kernel = builder.Build();
    }

    public async Task<string> GetChatResponseAsync(string userMessage)
    {
        var result = await _kernel.InvokePromptAsync(userMessage);
        Console.WriteLine(result);
        return result.ToString();
    }

    public async Task<string> GetChatResponseWithHistoryAsync(string userMessage, IEnumerable<ChatMessage> messages)
    {
        var chatCompletionService = _kernel.GetRequiredService<IChatCompletionService>();
        ChatHistory chatHistory = [];
        foreach (var message in messages)
        {
            if (message.Sender == "User")
            {
                chatHistory.AddUserMessage(message.Message);
            }
            else
            {
                chatHistory.AddAssistantMessage(message.Message);
            }
        }
        chatHistory.AddUserMessage(userMessage);

        var result = chatCompletionService.GetStreamingChatMessageContentsAsync(
            chatHistory: chatHistory,
            kernel: _kernel
        );

        var response = new StringBuilder();
        await foreach (var chunk in result)
        {
            response.Append(chunk);
        }
        return response.ToString();
    }
    
    public async Task<string> GetChatResponseWithRagAsync(string userMessage)
    {
        string pdfPath = Path.Combine(Directory.GetCurrentDirectory(), "Documents", "career-profiles.pdf");
        string content = ExtractTextFromPdf(pdfPath);

        var prompt = $"""
            You are an AI system designed to assist users with Azure Cloud certification inquiries, offering tips, advice, and recommendations as a knowledgeable adviser. 
            Engage with the user in a friendly and professional manner, as an advisor would. When presented with a scenario, you must reply with accuracy to inquirers' inquiries 
            using only descriptors provided in that same context. Use available resources to provide accurate and relevant certification information.
            Your work is to make sure that the response aligns to the user question and the context. Encourage the user to ask follow-up questions for further assistance. 
            If there is ever a situation where you are unsure of the potential answers, simply respond with "I don't have sufficient information to answer your question. 
            You must not generate content that may be harmful to someone physically or emotionally even if a user requests or creates a condition to rationalize that harmful content. 
            You must not generate content that is hateful, racist, sexist, lewd or violent.

            {content}

            User's interests and skills: {userMessage}
            """;
        
        var result = await _kernel.InvokePromptAsync(prompt);
        Console.WriteLine(result);
        return result.ToString();
    }

    private string ExtractTextFromPdf(string pdfPath)
    {
        var text = new StringBuilder();

        using (var document = PdfDocument.Open(pdfPath))
        {
            foreach (var page in document.GetPages())
            {
                var pageText = ContentOrderTextExtractor.GetText(page);
                text.AppendLine(pageText);
            }
        }

        return text.ToString();
    }
}