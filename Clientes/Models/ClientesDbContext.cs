namespace Clientes.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

public class ClientesDbContext: DbContext
{
    public ClientesDbContext(DbContextOptions db): base(db)
    {
       
    }

    public  DbSet<ClientesModel> Clientes { get; set; }
}
