using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddDisguiseVariants : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DisguiseVariant",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DisguiseId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Order = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DisguiseVariant", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DisguiseVariant_Disguise_DisguiseId",
                        column: x => x.DisguiseId,
                        principalTable: "Disguise",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DisguiseVariant_DisguiseId",
                table: "DisguiseVariant",
                column: "DisguiseId");

            migrationBuilder.Sql("""
                INSERT INTO [DisguiseVariant] ([DisguiseId], [Name], [Order])
                SELECT [Id], N'Ambient', 0 FROM [Disguise];
                """);

            migrationBuilder.AddColumn<int>(
                name: "VariantId",
                table: "DisguiseArea",
                type: "int",
                nullable: true);

            migrationBuilder.Sql("""
                UPDATE [area]
                SET [area].[VariantId] = [variant].[Id]
                FROM [DisguiseArea] AS [area]
                INNER JOIN [DisguiseVariant] AS [variant] ON [variant].[DisguiseId] = [area].[DisguiseId];
                """);

            migrationBuilder.AlterColumn<int>(
                name: "VariantId",
                table: "DisguiseArea",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            // Drop the disguise link before adding the variant link. SQL Server rejects
            // two cascade paths that both delete DisguiseArea.
            migrationBuilder.DropForeignKey(
                name: "FK_DisguiseArea_Disguise_DisguiseId",
                table: "DisguiseArea");

            migrationBuilder.DropIndex(
                name: "IX_DisguiseArea_DisguiseId",
                table: "DisguiseArea");

            migrationBuilder.DropColumn(
                name: "DisguiseId",
                table: "DisguiseArea");

            migrationBuilder.CreateIndex(
                name: "IX_DisguiseArea_VariantId",
                table: "DisguiseArea",
                column: "VariantId");

            migrationBuilder.AddForeignKey(
                name: "FK_DisguiseArea_DisguiseVariant_VariantId",
                table: "DisguiseArea",
                column: "VariantId",
                principalTable: "DisguiseVariant",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DisguiseId",
                table: "DisguiseArea",
                type: "int",
                nullable: true);

            migrationBuilder.Sql("""
                UPDATE [area]
                SET [area].[DisguiseId] = [variant].[DisguiseId]
                FROM [DisguiseArea] AS [area]
                INNER JOIN [DisguiseVariant] AS [variant] ON [variant].[Id] = [area].[VariantId];
                """);

            migrationBuilder.AlterColumn<int>(
                name: "DisguiseId",
                table: "DisguiseArea",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.DropForeignKey(
                name: "FK_DisguiseArea_DisguiseVariant_VariantId",
                table: "DisguiseArea");

            migrationBuilder.DropIndex(
                name: "IX_DisguiseArea_VariantId",
                table: "DisguiseArea");

            migrationBuilder.DropColumn(
                name: "VariantId",
                table: "DisguiseArea");

            migrationBuilder.CreateIndex(
                name: "IX_DisguiseArea_DisguiseId",
                table: "DisguiseArea",
                column: "DisguiseId");

            migrationBuilder.AddForeignKey(
                name: "FK_DisguiseArea_Disguise_DisguiseId",
                table: "DisguiseArea",
                column: "DisguiseId",
                principalTable: "Disguise",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.DropTable(
                name: "DisguiseVariant");
        }
    }
}
