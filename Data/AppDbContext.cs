using CoffeeShop.Models;
using Microsoft.EntityFrameworkCore;

namespace CoffeeShop.Data;

public class AppDbContext (DbContextOptions<AppDbContext> options) : DbContext(options)
{
    // Definição do DbSet para as entidades da aplicação CoffeeShop
    public DbSet<ChatModel> Chats { get; set; }
    public DbSet<ChatMessageModel> Messages { get; set; }
}
