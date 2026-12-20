using CustomersMvc.Models;
using Microsoft.EntityFrameworkCore;

namespace CustomersMvc.Data;

public sealed class CustomerContext(DbContextOptions<CustomerContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();
}
