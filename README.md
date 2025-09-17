Semantic Kernel Chat Bot
-------------------------------------------------------
This is a starter project to learn how to use semantic kernel SDK in ASP.NET Core:
- Add a chat bot to MVC web application
- Implement chat history
- Implement RAG with Semantic Kernel

Chat Endpoints
\SKWebChatbot\Controllers\ChatController.cs

Chat Popup view 
\SKWebChatbot\Views\Shared\_ChatPopup.cshtml
\SKWebChatbot\wwwroot\css\site.css

Chat history log database using sqllite

Download .net9 if you haven't done yet
Clone the project

dotnet build
dotnet tool install --global dotnet-ef or dotnet tool update --global dotnet-ef
dotnet ef migrations add Initial
dotnet ef database update

Update the LLM model endpoint, key, and deployed model name in appsettings.json 
dotnet run

Future enhancements:
Advanced RAG with embedding and vector database
Enhance the chat bot with function call or plugins