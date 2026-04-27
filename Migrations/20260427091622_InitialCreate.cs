using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ImtahanProgrami.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Dersler",
                columns: table => new
                {
                    DersKodu = table.Column<string>(type: "char(3)", maxLength: 3, nullable: false),
                    DersAdi = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    Sinif = table.Column<int>(type: "numeric(2,0)", nullable: false),
                    MuellimAdi = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    MuellimSoyadi = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dersler", x => x.DersKodu);
                });

            migrationBuilder.CreateTable(
                name: "Sagirdler",
                columns: table => new
                {
                    Nomre = table.Column<int>(type: "numeric(5,0)", nullable: false),
                    Ad = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    Soyad = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    Sinif = table.Column<int>(type: "numeric(2,0)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sagirdler", x => x.Nomre);
                });

            migrationBuilder.CreateTable(
                name: "Imtahanlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    DersKodu = table.Column<string>(type: "char(3)", maxLength: 3, nullable: false),
                    SagirdNomresi = table.Column<int>(type: "numeric(5,0)", nullable: false),
                    ImtahanTarixi = table.Column<DateTime>(type: "date", nullable: false),
                    Qiymet = table.Column<int>(type: "numeric(1,0)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Imtahanlar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Imtahanlar_Dersler_DersKodu",
                        column: x => x.DersKodu,
                        principalTable: "Dersler",
                        principalColumn: "DersKodu",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Imtahanlar_Sagirdler_SagirdNomresi",
                        column: x => x.SagirdNomresi,
                        principalTable: "Sagirdler",
                        principalColumn: "Nomre",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Imtahanlar_DersKodu",
                table: "Imtahanlar",
                column: "DersKodu");

            migrationBuilder.CreateIndex(
                name: "IX_Imtahanlar_SagirdNomresi",
                table: "Imtahanlar",
                column: "SagirdNomresi");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Imtahanlar");

            migrationBuilder.DropTable(
                name: "Dersler");

            migrationBuilder.DropTable(
                name: "Sagirdler");
        }
    }
}
