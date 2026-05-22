using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PetCareManagement.Persistence.Contexts.Migrations
{
    /// <inheritdoc />
    public partial class modifiedUserImage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Image",
                table: "AspNetUsers",
                type: "nvarchar(512)",
                maxLength: 512,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(512)",
                oldMaxLength: 512,
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 1L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 11, 39, 35, 422, DateTimeKind.Local).AddTicks(4894));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 2L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 11, 39, 35, 422, DateTimeKind.Local).AddTicks(4909));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 3L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 11, 39, 35, 422, DateTimeKind.Local).AddTicks(4912));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 4L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 11, 39, 35, 422, DateTimeKind.Local).AddTicks(4914));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 5L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 11, 39, 35, 422, DateTimeKind.Local).AddTicks(4916));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 6L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 11, 39, 35, 422, DateTimeKind.Local).AddTicks(4917));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 7L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 11, 39, 35, 422, DateTimeKind.Local).AddTicks(4919));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 8L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 11, 39, 35, 422, DateTimeKind.Local).AddTicks(4920));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 9L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 11, 39, 35, 422, DateTimeKind.Local).AddTicks(4922));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 10L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 11, 39, 35, 422, DateTimeKind.Local).AddTicks(4924));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 11L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 11, 39, 35, 422, DateTimeKind.Local).AddTicks(4926));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 12L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 11, 39, 35, 422, DateTimeKind.Local).AddTicks(4968));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 13L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 11, 39, 35, 422, DateTimeKind.Local).AddTicks(4969));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 14L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 11, 39, 35, 422, DateTimeKind.Local).AddTicks(4971));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 15L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 11, 39, 35, 422, DateTimeKind.Local).AddTicks(4972));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 16L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 11, 39, 35, 422, DateTimeKind.Local).AddTicks(4973));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 17L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 11, 39, 35, 422, DateTimeKind.Local).AddTicks(4974));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 18L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 11, 39, 35, 422, DateTimeKind.Local).AddTicks(4975));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 19L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 11, 39, 35, 422, DateTimeKind.Local).AddTicks(4977));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 20L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 11, 39, 35, 422, DateTimeKind.Local).AddTicks(4978));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 21L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 11, 39, 35, 422, DateTimeKind.Local).AddTicks(4979));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 22L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 11, 39, 35, 422, DateTimeKind.Local).AddTicks(4980));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 23L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 11, 39, 35, 422, DateTimeKind.Local).AddTicks(4982));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 24L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 11, 39, 35, 422, DateTimeKind.Local).AddTicks(4983));

            migrationBuilder.UpdateData(
                table: "PetSpecies",
                keyColumn: "Id",
                keyValue: 1L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 11, 39, 35, 423, DateTimeKind.Local).AddTicks(2686));

            migrationBuilder.UpdateData(
                table: "PetSpecies",
                keyColumn: "Id",
                keyValue: 2L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 11, 39, 35, 423, DateTimeKind.Local).AddTicks(2695));

            migrationBuilder.UpdateData(
                table: "PetSpecies",
                keyColumn: "Id",
                keyValue: 3L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 11, 39, 35, 423, DateTimeKind.Local).AddTicks(2697));

            migrationBuilder.UpdateData(
                table: "PetSpecies",
                keyColumn: "Id",
                keyValue: 4L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 11, 39, 35, 423, DateTimeKind.Local).AddTicks(2698));

            migrationBuilder.UpdateData(
                table: "PetSpecies",
                keyColumn: "Id",
                keyValue: 5L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 11, 39, 35, 423, DateTimeKind.Local).AddTicks(2699));

            migrationBuilder.UpdateData(
                table: "PetSpecies",
                keyColumn: "Id",
                keyValue: 6L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 11, 39, 35, 423, DateTimeKind.Local).AddTicks(2700));

            migrationBuilder.UpdateData(
                table: "PetSpecies",
                keyColumn: "Id",
                keyValue: 7L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 11, 39, 35, 423, DateTimeKind.Local).AddTicks(2701));

            migrationBuilder.UpdateData(
                table: "PetSpecies",
                keyColumn: "Id",
                keyValue: 8L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 11, 39, 35, 423, DateTimeKind.Local).AddTicks(2702));

            migrationBuilder.UpdateData(
                table: "TimeSlot",
                keyColumn: "Id",
                keyValue: 1L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 11, 39, 35, 429, DateTimeKind.Local).AddTicks(785));

            migrationBuilder.UpdateData(
                table: "TimeSlot",
                keyColumn: "Id",
                keyValue: 2L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 11, 39, 35, 429, DateTimeKind.Local).AddTicks(798));

            migrationBuilder.UpdateData(
                table: "TimeSlot",
                keyColumn: "Id",
                keyValue: 3L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 11, 39, 35, 429, DateTimeKind.Local).AddTicks(800));

            migrationBuilder.UpdateData(
                table: "TimeSlot",
                keyColumn: "Id",
                keyValue: 4L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 11, 39, 35, 429, DateTimeKind.Local).AddTicks(802));

            migrationBuilder.UpdateData(
                table: "TimeSlot",
                keyColumn: "Id",
                keyValue: 5L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 11, 39, 35, 429, DateTimeKind.Local).AddTicks(804));

            migrationBuilder.UpdateData(
                table: "TimeSlot",
                keyColumn: "Id",
                keyValue: 6L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 11, 39, 35, 429, DateTimeKind.Local).AddTicks(805));

            migrationBuilder.UpdateData(
                table: "TimeSlot",
                keyColumn: "Id",
                keyValue: 7L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 11, 39, 35, 429, DateTimeKind.Local).AddTicks(807));

            migrationBuilder.UpdateData(
                table: "TimeSlot",
                keyColumn: "Id",
                keyValue: 8L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 11, 39, 35, 429, DateTimeKind.Local).AddTicks(808));

            migrationBuilder.UpdateData(
                table: "TimeSlot",
                keyColumn: "Id",
                keyValue: 9L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 11, 39, 35, 429, DateTimeKind.Local).AddTicks(810));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Image",
                table: "AspNetUsers",
                type: "nvarchar(512)",
                maxLength: 512,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(512)",
                oldMaxLength: 512);

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 1L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 8, 37, 38, 512, DateTimeKind.Local).AddTicks(793));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 2L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 8, 37, 38, 512, DateTimeKind.Local).AddTicks(824));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 3L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 8, 37, 38, 512, DateTimeKind.Local).AddTicks(828));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 4L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 8, 37, 38, 512, DateTimeKind.Local).AddTicks(831));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 5L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 8, 37, 38, 512, DateTimeKind.Local).AddTicks(835));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 6L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 8, 37, 38, 512, DateTimeKind.Local).AddTicks(839));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 7L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 8, 37, 38, 512, DateTimeKind.Local).AddTicks(842));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 8L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 8, 37, 38, 512, DateTimeKind.Local).AddTicks(846));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 9L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 8, 37, 38, 512, DateTimeKind.Local).AddTicks(849));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 10L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 8, 37, 38, 512, DateTimeKind.Local).AddTicks(852));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 11L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 8, 37, 38, 512, DateTimeKind.Local).AddTicks(856));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 12L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 8, 37, 38, 512, DateTimeKind.Local).AddTicks(859));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 13L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 8, 37, 38, 512, DateTimeKind.Local).AddTicks(863));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 14L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 8, 37, 38, 512, DateTimeKind.Local).AddTicks(866));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 15L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 8, 37, 38, 512, DateTimeKind.Local).AddTicks(869));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 16L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 8, 37, 38, 512, DateTimeKind.Local).AddTicks(872));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 17L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 8, 37, 38, 512, DateTimeKind.Local).AddTicks(875));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 18L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 8, 37, 38, 512, DateTimeKind.Local).AddTicks(879));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 19L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 8, 37, 38, 512, DateTimeKind.Local).AddTicks(882));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 20L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 8, 37, 38, 512, DateTimeKind.Local).AddTicks(885));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 21L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 8, 37, 38, 512, DateTimeKind.Local).AddTicks(888));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 22L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 8, 37, 38, 512, DateTimeKind.Local).AddTicks(892));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 23L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 8, 37, 38, 512, DateTimeKind.Local).AddTicks(895));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 24L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 8, 37, 38, 512, DateTimeKind.Local).AddTicks(898));

            migrationBuilder.UpdateData(
                table: "PetSpecies",
                keyColumn: "Id",
                keyValue: 1L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 8, 37, 38, 514, DateTimeKind.Local).AddTicks(9990));

            migrationBuilder.UpdateData(
                table: "PetSpecies",
                keyColumn: "Id",
                keyValue: 2L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 8, 37, 38, 515, DateTimeKind.Local).AddTicks(16));

            migrationBuilder.UpdateData(
                table: "PetSpecies",
                keyColumn: "Id",
                keyValue: 3L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 8, 37, 38, 515, DateTimeKind.Local).AddTicks(20));

            migrationBuilder.UpdateData(
                table: "PetSpecies",
                keyColumn: "Id",
                keyValue: 4L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 8, 37, 38, 515, DateTimeKind.Local).AddTicks(24));

            migrationBuilder.UpdateData(
                table: "PetSpecies",
                keyColumn: "Id",
                keyValue: 5L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 8, 37, 38, 515, DateTimeKind.Local).AddTicks(27));

            migrationBuilder.UpdateData(
                table: "PetSpecies",
                keyColumn: "Id",
                keyValue: 6L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 8, 37, 38, 515, DateTimeKind.Local).AddTicks(43));

            migrationBuilder.UpdateData(
                table: "PetSpecies",
                keyColumn: "Id",
                keyValue: 7L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 8, 37, 38, 515, DateTimeKind.Local).AddTicks(75));

            migrationBuilder.UpdateData(
                table: "PetSpecies",
                keyColumn: "Id",
                keyValue: 8L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 8, 37, 38, 515, DateTimeKind.Local).AddTicks(78));

            migrationBuilder.UpdateData(
                table: "TimeSlot",
                keyColumn: "Id",
                keyValue: 1L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 8, 37, 38, 533, DateTimeKind.Local).AddTicks(9752));

            migrationBuilder.UpdateData(
                table: "TimeSlot",
                keyColumn: "Id",
                keyValue: 2L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 8, 37, 38, 533, DateTimeKind.Local).AddTicks(9780));

            migrationBuilder.UpdateData(
                table: "TimeSlot",
                keyColumn: "Id",
                keyValue: 3L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 8, 37, 38, 533, DateTimeKind.Local).AddTicks(9786));

            migrationBuilder.UpdateData(
                table: "TimeSlot",
                keyColumn: "Id",
                keyValue: 4L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 8, 37, 38, 533, DateTimeKind.Local).AddTicks(9790));

            migrationBuilder.UpdateData(
                table: "TimeSlot",
                keyColumn: "Id",
                keyValue: 5L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 8, 37, 38, 533, DateTimeKind.Local).AddTicks(9794));

            migrationBuilder.UpdateData(
                table: "TimeSlot",
                keyColumn: "Id",
                keyValue: 6L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 8, 37, 38, 533, DateTimeKind.Local).AddTicks(9798));

            migrationBuilder.UpdateData(
                table: "TimeSlot",
                keyColumn: "Id",
                keyValue: 7L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 8, 37, 38, 533, DateTimeKind.Local).AddTicks(9802));

            migrationBuilder.UpdateData(
                table: "TimeSlot",
                keyColumn: "Id",
                keyValue: 8L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 8, 37, 38, 533, DateTimeKind.Local).AddTicks(9867));

            migrationBuilder.UpdateData(
                table: "TimeSlot",
                keyColumn: "Id",
                keyValue: 9L,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 4, 8, 37, 38, 533, DateTimeKind.Local).AddTicks(9871));
        }
    }
}
