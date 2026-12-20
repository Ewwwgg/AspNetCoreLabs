using CustomersMvc.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace CustomersMvc.Data.Migrations;

[DbContext(typeof(CustomerContext))]
public sealed class CustomerContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder) => Describe(modelBuilder);

    internal static void Describe(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "8.0.28").HasAnnotation("Relational:MaxIdentifierLength", 128);
        modelBuilder.UseIdentityColumns();
        modelBuilder.Entity(typeof(Customer).FullName!, customer =>
        {
            customer.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int").UseIdentityColumn();
            customer.Property<string>("FirstName").IsRequired().HasMaxLength(80).HasColumnType("nvarchar(80)");
            customer.Property<string>("LastName").IsRequired().HasMaxLength(80).HasColumnType("nvarchar(80)");
            customer.Property<string>("Email").IsRequired().HasMaxLength(254).HasColumnType("nvarchar(254)");
            customer.HasKey("Id");
            customer.ToTable("Customers");
        });
    }
}
