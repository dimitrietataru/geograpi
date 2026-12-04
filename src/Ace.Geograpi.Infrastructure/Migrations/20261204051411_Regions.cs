using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Ace.Geograpi.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261204051411_Regions : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "NameLocal",
            schema: "public",
            table: "cities",
            type: "character varying(200)",
            maxLength: 200,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "character varying(200)",
            oldMaxLength: 200,
            oldDefaultValue: "");

        migrationBuilder.CreateTable(
            name: "regions",
            schema: "public",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                CountryId = table.Column<int>(type: "integer", nullable: false),
                CapitalCityId = table.Column<int>(type: "integer", nullable: true),
                Code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                CodeShort = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                NameLocal = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                NameLong = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                Area = table.Column<double>(type: "double precision", precision: 10, scale: 2, nullable: false, defaultValue: 0.0),
                Population = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                GoogleId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false, defaultValue: ""),
                PointLat = table.Column<decimal>(type: "numeric(11,8)", precision: 11, scale: 8, nullable: false, defaultValue: 0m),
                PointLng = table.Column<decimal>(type: "numeric(11,8)", precision: 11, scale: 8, nullable: false, defaultValue: 0m),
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
                table.PrimaryKey("PK_regions", x => x.Id);
                table.ForeignKey(
                    name: "FK_regions_cities_CapitalCityId",
                    column: x => x.CapitalCityId,
                    principalSchema: "public",
                    principalTable: "cities",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "FK_regions_countries_CountryId",
                    column: x => x.CountryId,
                    principalSchema: "public",
                    principalTable: "countries",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_regions_CapitalCityId",
            schema: "public",
            table: "regions",
            column: "CapitalCityId");

        migrationBuilder.CreateIndex(
            name: "IX_Regions_Code",
            schema: "public",
            table: "regions",
            column: "Code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_regions_CountryId",
            schema: "public",
            table: "regions",
            column: "CountryId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "regions",
            schema: "public");

        migrationBuilder.AlterColumn<string>(
            name: "NameLocal",
            schema: "public",
            table: "cities",
            type: "character varying(200)",
            maxLength: 200,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "character varying(200)",
            oldMaxLength: 200);
    }
}
