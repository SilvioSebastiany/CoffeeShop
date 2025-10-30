using CoffeeShop.Data;
using CoffeeShop.Extensions;
using CoffeeShop.Models;
using CoffeeShop.Prompts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.SemanticKernel.ChatCompletion;

namespace CoffeeShop.Controllers;

[ApiController]
[Route("[controller]")]
public class Mensagens : ControllerBase
{
    private readonly IChatCompletionService _chatCompletionService;
    private readonly AppDbContext _context;

    public Mensagens(IChatCompletionService chatCompletionService, AppDbContext context)
    {
        _chatCompletionService = chatCompletionService;
        _context = context;
    }

    private string Prompt { get; set; } = string.Empty;
    private string? Summary { get; set; }
    private ChatHistory History { get; set; } = [];
    private ChatModel? _model = null;

    private async Task OnInitializeAsync()
    {
        History.AddSystemMessage(SystemPrompt.Default);

        _model = await _context.Chats.FirstOrDefaultAsync();

        if (_model is null)
        {
            // Criar um novo chat se não existir nenhum
            _model = new ChatModel
            {
                Id = Guid.NewGuid(),
                Title = "Novo Chat CoffeeShop",
                StartedAt = DateTime.UtcNow
            };

            _context.Chats.Add(_model);
            await _context.SaveChangesAsync();

            // Recarregar o modelo do contexto para garantir que está sendo rastreado
            _model = await _context.Chats.FirstAsync(c => c.Id == _model.Id);
            return;
        }

        var messages = await _context.Messages
            .AsNoTracking()
            .Take(10)
            .Where(m => m.ChatId == _model.Id)
            .ToListAsync();

        _model.Messages = messages;

        var context = string.Join(", ", messages.Select(x => x.Content));
        if (!string.IsNullOrEmpty(context))
        {
            var summary = await _chatCompletionService.GetChatMessageContentAsync(context);
            Summary = summary.Content ?? string.Empty;
            History.AddMessage(AuthorRole.Assistant, Summary);
        }
    }

    async Task OnSendAsync()
    {
        if (string.IsNullOrEmpty(Prompt))
            return;

        // Garantir que o modelo está anexado ao contexto
        if (_model != null && !_context.Entry(_model).IsKeySet)
        {
            _context.Chats.Attach(_model);
        }

        var userMessage = new ChatMessageModel
        {
            Id = Guid.NewGuid(),
            ChatId = _model!.Id,
            Content = Prompt,
            Role = AuthorRole.User.Map(),
            ChatModel = _model
        };

        await _context.Messages.AddAsync(userMessage);

        History.AddUserMessage(Prompt);
        var response = await _chatCompletionService.GetChatMessageContentAsync(History);
        History.Add(response);
        Prompt = string.Empty;

        var assistantMessage = new ChatMessageModel
        {
            Id = Guid.NewGuid(),
            ChatId = _model!.Id,
            Content = response.Content ?? string.Empty,
            Role = AuthorRole.Assistant.Map(),
            ChatModel = _model
        };

        await _context.Messages.AddAsync(assistantMessage);
        await _context.SaveChangesAsync();
    }


    [HttpPost("enviar")]
    public async Task<IActionResult> Enviar([FromBody] string mensagem)
    {
        await OnInitializeAsync();

        Prompt = mensagem;
        await OnSendAsync();

        return Ok(new
        {
            resposta = History.Last().Content,
            chatId = _model!.Id
        });
    }

    [HttpGet("listar")]
    public async Task<IActionResult> ListarMensagens()
    {
        var mensagens = await _context.Messages
            .OrderBy(m => m.Id)
            .Select(m => new
            {
                m.Id,
                m.Role,
                m.Content,
                m.ChatId
            })
            .ToListAsync();

        return Ok(mensagens);
    }

    [HttpGet("listar/{chatId}")]
    public async Task<IActionResult> ListarMensagensPorChat(Guid chatId)
    {
        var mensagens = await _context.Messages
            .Where(m => m.ChatId == chatId)
            .OrderBy(m => m.Id)
            .Select(m => new
            {
                m.Id,
                m.Role,
                m.Content,
                m.ChatId
            })
            .ToListAsync();

        return Ok(mensagens);
    }
}
