using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Ace.Geograpi.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261215032747_Initial : Migration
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
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                code = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false),
                name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                google_id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false, defaultValue: ""),
                boundary_n = table.Column<decimal>(type: "numeric(11,8)", precision: 11, scale: 8, nullable: false, defaultValue: 0m),
                boundary_s = table.Column<decimal>(type: "numeric(11,8)", precision: 11, scale: 8, nullable: false, defaultValue: 0m),
                boundary_e = table.Column<decimal>(type: "numeric(11,8)", precision: 11, scale: 8, nullable: false, defaultValue: 0m),
                boundary_w = table.Column<decimal>(type: "numeric(11,8)", precision: 11, scale: 8, nullable: false, defaultValue: 0m),
                center_lat = table.Column<decimal>(type: "numeric(11,8)", precision: 11, scale: 8, nullable: false, defaultValue: 0m),
                center_lng = table.Column<decimal>(type: "numeric(11,8)", precision: 11, scale: 8, nullable: false, defaultValue: 0m),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                created_by = table.Column<int>(type: "integer", nullable: false),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<int>(type: "integer", nullable: false),
                is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                deleted_by = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_continents", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "countries",
            schema: "public",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                continent_id = table.Column<int>(type: "integer", nullable: false),
                code = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false),
                code_a3 = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                name_official = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                area = table.Column<double>(type: "double precision", precision: 10, scale: 2, nullable: false, defaultValue: 0.0),
                population = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                google_id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false, defaultValue: ""),
                boundary_n = table.Column<decimal>(type: "numeric(11,8)", precision: 11, scale: 8, nullable: false, defaultValue: 0m),
                boundary_s = table.Column<decimal>(type: "numeric(11,8)", precision: 11, scale: 8, nullable: false, defaultValue: 0m),
                boundary_e = table.Column<decimal>(type: "numeric(11,8)", precision: 11, scale: 8, nullable: false, defaultValue: 0m),
                boundary_w = table.Column<decimal>(type: "numeric(11,8)", precision: 11, scale: 8, nullable: false, defaultValue: 0m),
                center_lat = table.Column<decimal>(type: "numeric(11,8)", precision: 11, scale: 8, nullable: false, defaultValue: 0m),
                center_lng = table.Column<decimal>(type: "numeric(11,8)", precision: 11, scale: 8, nullable: false, defaultValue: 0m),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                created_by = table.Column<int>(type: "integer", nullable: false),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<int>(type: "integer", nullable: false),
                is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                deleted_by = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_countries", x => x.id);
                table.ForeignKey(
                    name: "fk_countries_continents_continent_id",
                    column: x => x.continent_id,
                    principalSchema: "public",
                    principalTable: "continents",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "cities",
            schema: "public",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                country_id = table.Column<int>(type: "integer", nullable: false),
                code = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: false),
                name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                name_local = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                population = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                google_id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false, defaultValue: ""),
                point_lat = table.Column<decimal>(type: "numeric(11,8)", precision: 11, scale: 8, nullable: false, defaultValue: 0m),
                point_lng = table.Column<decimal>(type: "numeric(11,8)", precision: 11, scale: 8, nullable: false, defaultValue: 0m),
                type = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                created_by = table.Column<int>(type: "integer", nullable: false),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<int>(type: "integer", nullable: false),
                is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                deleted_by = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_cities", x => x.id);
                table.ForeignKey(
                    name: "fk_cities_countries_country_id",
                    column: x => x.country_id,
                    principalSchema: "public",
                    principalTable: "countries",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "places",
            schema: "public",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                country_id = table.Column<int>(type: "integer", nullable: false),
                code = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                name_display = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                address = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false, defaultValue: ""),
                google_id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false, defaultValue: ""),
                point_lat = table.Column<decimal>(type: "numeric(11,8)", precision: 11, scale: 8, nullable: false, defaultValue: 0m),
                point_lng = table.Column<decimal>(type: "numeric(11,8)", precision: 11, scale: 8, nullable: false, defaultValue: 0m),
                altitude = table.Column<decimal>(type: "numeric(8,2)", precision: 8, scale: 2, nullable: false, defaultValue: 0m),
                rating = table.Column<decimal>(type: "numeric(2,1)", precision: 2, scale: 1, nullable: false, defaultValue: 0m),
                rating_count = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                global_rating = table.Column<decimal>(type: "numeric(6,3)", precision: 6, scale: 3, nullable: false, defaultValue: 0m),
                local_rating = table.Column<decimal>(type: "numeric(6,3)", precision: 6, scale: 3, nullable: false, defaultValue: 0m),
                type = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                category = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                feature = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                created_by = table.Column<int>(type: "integer", nullable: false),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<int>(type: "integer", nullable: false),
                is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                deleted_by = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_places", x => x.id);
                table.ForeignKey(
                    name: "fk_places_countries_country_id",
                    column: x => x.country_id,
                    principalSchema: "public",
                    principalTable: "countries",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "regions",
            schema: "public",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                country_id = table.Column<int>(type: "integer", nullable: false),
                capital_city_id = table.Column<int>(type: "integer", nullable: true),
                code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                code_short = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                name_local = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                name_long = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                area = table.Column<double>(type: "double precision", precision: 10, scale: 2, nullable: false, defaultValue: 0.0),
                population = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                google_id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false, defaultValue: ""),
                point_lat = table.Column<decimal>(type: "numeric(11,8)", precision: 11, scale: 8, nullable: false, defaultValue: 0m),
                point_lng = table.Column<decimal>(type: "numeric(11,8)", precision: 11, scale: 8, nullable: false, defaultValue: 0m),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                created_by = table.Column<int>(type: "integer", nullable: false),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<int>(type: "integer", nullable: false),
                is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                deleted_by = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_regions", x => x.id);
                table.ForeignKey(
                    name: "fk_regions_cities_capital_city_id",
                    column: x => x.capital_city_id,
                    principalSchema: "public",
                    principalTable: "cities",
                    principalColumn: "id",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "fk_regions_countries_country_id",
                    column: x => x.country_id,
                    principalSchema: "public",
                    principalTable: "countries",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "ix_app_cities_code",
            schema: "public",
            table: "cities",
            column: "code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_cities_country_id",
            schema: "public",
            table: "cities",
            column: "country_id");

        migrationBuilder.CreateIndex(
            name: "ix_countries_continent_id",
            schema: "public",
            table: "countries",
            column: "continent_id");

        migrationBuilder.CreateIndex(
            name: "ix_app_places_code",
            schema: "public",
            table: "places",
            column: "code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_places_country_id",
            schema: "public",
            table: "places",
            column: "country_id");

        migrationBuilder.CreateIndex(
            name: "ix_app_regions_code",
            schema: "public",
            table: "regions",
            column: "code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_regions_capital_city_id",
            schema: "public",
            table: "regions",
            column: "capital_city_id");

        migrationBuilder.CreateIndex(
            name: "ix_regions_country_id",
            schema: "public",
            table: "regions",
            column: "country_id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "places",
            schema: "public");

        migrationBuilder.DropTable(
            name: "regions",
            schema: "public");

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
