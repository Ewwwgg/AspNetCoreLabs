using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace CustomersMvc.Data.Migrations;

[DbContext(typeof(CustomerContext))]
[Migration("20260115000000_InitialCustomers")]
public sealed class InitialCustomers : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable("Customers", table => new
        {
            Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
            FirstName = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
            LastName = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
            Email = table.Column<string>(type: "nvarchar(254)", maxLength: 254, nullable: false)
        }, constraints: table => table.PrimaryKey("PK_Customers", x => x.Id));

        migrationBuilder.InsertData("Customers", ["Id", "FirstName", "LastName", "Email"], values: new object[,]
        {
            { 1, "Софія", "Коваленко", "sofia@example.org" },
            { 2, "Андрій", "Шевченко", "andrii@example.org" },
            { 3, "Ірина", "Бондар", "iryna@example.org" },
            { 4, "Максим", "Ткаченко", "maksym@example.org" }
        }, columnTypes: ["int", "nvarchar(80)", "nvarchar(80)", "nvarchar(254)"]);
    }

    protected override void BuildTargetModel(Microsoft.EntityFrameworkCore.ModelBuilder modelBuilder)
        => CustomerContextModelSnapshot.Describe(modelBuilder);

    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.DropTable("Customers");
}
