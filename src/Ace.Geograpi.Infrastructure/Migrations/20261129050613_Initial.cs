using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Ace.Geograpi.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261129050613_Initial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "public");

        migrationBuilder.CreateTable(
            name: "continents",
            schema: "public",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Code = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false),
                Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                GoogleId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false, defaultValue: ""),
                BoundaryN = table.Column<decimal>(type: "numeric(11,8)", precision: 11, scale: 8, nullable: false, defaultValue: 0m),
                BoundaryS = table.Column<decimal>(type: "numeric(11,8)", precision: 11, scale: 8, nullable: false, defaultValue: 0m),
                BoundaryE = table.Column<decimal>(type: "numeric(11,8)", precision: 11, scale: 8, nullable: false, defaultValue: 0m),
                BoundaryW = table.Column<decimal>(type: "numeric(11,8)", precision: 11, scale: 8, nullable: false, defaultValue: 0m),
                CenterLat = table.Column<decimal>(type: "numeric(11,8)", precision: 11, scale: 8, nullable: false, defaultValue: 0m),
                CenterLng = table.Column<decimal>(type: "numeric(11,8)", precision: 11, scale: 8, nullable: false, defaultValue: 0m),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                CreatedBy = table.Column<int>(type: "integer", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                UpdatedBy = table.Column<int>(type: "integer", nullable: false),
                IsDeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                DeletedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                DeletedBy = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_continents", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "countries",
            schema: "public",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                ContinentId = table.Column<int>(type: "integer", nullable: false),
                Code = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false),
                CodeA3 = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                NameOfficial = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Area = table.Column<double>(type: "double precision", precision: 10, scale: 2, nullable: false, defaultValue: 0.0),
                Population = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                GoogleId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false, defaultValue: ""),
                BoundaryN = table.Column<decimal>(type: "numeric(11,8)", precision: 11, scale: 8, nullable: false, defaultValue: 0m),
                BoundaryS = table.Column<decimal>(type: "numeric(11,8)", precision: 11, scale: 8, nullable: false, defaultValue: 0m),
                BoundaryE = table.Column<decimal>(type: "numeric(11,8)", precision: 11, scale: 8, nullable: false, defaultValue: 0m),
                BoundaryW = table.Column<decimal>(type: "numeric(11,8)", precision: 11, scale: 8, nullable: false, defaultValue: 0m),
                CenterLat = table.Column<decimal>(type: "numeric(11,8)", precision: 11, scale: 8, nullable: false, defaultValue: 0m),
                CenterLng = table.Column<decimal>(type: "numeric(11,8)", precision: 11, scale: 8, nullable: false, defaultValue: 0m),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                CreatedBy = table.Column<int>(type: "integer", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                UpdatedBy = table.Column<int>(type: "integer", nullable: false),
                IsDeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                DeletedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                DeletedBy = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_countries", x => x.Id);
                table.ForeignKey(
                    name: "FK_countries_continents_ContinentId",
                    column: x => x.ContinentId,
                    principalSchema: "public",
                    principalTable: "continents",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "cities",
            schema: "public",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                CountryId = table.Column<int>(type: "integer", nullable: false),
                Code = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: false),
                Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                NameLocal = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false, defaultValue: ""),
                Population = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                GoogleId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false, defaultValue: ""),
                PointLat = table.Column<decimal>(type: "numeric(11,8)", precision: 11, scale: 8, nullable: false, defaultValue: 0m),
                PointLng = table.Column<decimal>(type: "numeric(11,8)", precision: 11, scale: 8, nullable: false, defaultValue: 0m),
                Type = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                CreatedBy = table.Column<int>(type: "integer", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                UpdatedBy = table.Column<int>(type: "integer", nullable: false),
                IsDeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                DeletedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                DeletedBy = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_cities", x => x.Id);
                table.ForeignKey(
                    name: "FK_cities_countries_CountryId",
                    column: x => x.CountryId,
                    principalSchema: "public",
                    principalTable: "countries",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Cities_Code",
            schema: "public",
            table: "cities",
            column: "Code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_cities_CountryId",
            schema: "public",
            table: "cities",
            column: "CountryId");

        migrationBuilder.CreateIndex(
            name: "IX_countries_ContinentId",
            schema: "public",
            table: "countries",
            column: "ContinentId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "cities",
            schema: "public");

        migrationBuilder.DropTable(
            name: "countries",
            schema: "public");

        migrationBuilder.DropTable(
            name: "continents",
            schema: "public");
    }
}
