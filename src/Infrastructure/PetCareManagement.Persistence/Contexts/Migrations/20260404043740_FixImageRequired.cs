using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PetCareManagement.Persistence.Contexts.Migrations
{
    /// <inheritdoc />
    public partial class FixImageRequired : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Appointments_AspNetUsers_AppUserId",
                table: "Appointments");

            migrationBuilder.DropForeignKey(
                name: "FK_Appointments_Customers_CustomerId",
                table: "Appointments");

            migrationBuilder.DropForeignKey(
                name: "FK_Appointments_ServiceProvider_ServiceProviderId",
                table: "Appointments");

            migrationBuilder.DropForeignKey(
                name: "FK_Appointments_TimeSlot_TimeSlotId",
                table: "Appointments");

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

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_AppointmentDate_TimeSlotId_ServiceProviderId",
                table: "Appointments",
                columns: new[] { "AppointmentDate", "TimeSlotId", "ServiceProviderId" },
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.AddForeignKey(
                name: "FK_Appointments_AspNetUsers_AppUserId",
                table: "Appointments",
                column: "AppUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Appointments_Customers_CustomerId",
                table: "Appointments",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Appointments_ServiceProvider_ServiceProviderId",
                table: "Appointments",
                column: "ServiceProviderId",
                principalTable: "ServiceProvider",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Appointments_TimeSlot_TimeSlotId",
                table: "Appointments",
                column: "TimeSlotId",
                principalTable: "TimeSlot",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Appointments_AspNetUsers_AppUserId",
                table: "Appointments");

            migrationBuilder.DropForeignKey(
                name: "FK_Appointments_Customers_CustomerId",
                table: "Appointments");

            migrationBuilder.DropForeignKey(
                name: "FK_Appointments_ServiceProvider_ServiceProviderId",
                table: "Appointments");

            migrationBuilder.DropForeignKey(
                name: "FK_Appointments_TimeSlot_TimeSlotId",
                table: "Appointments");

            migrationBuilder.DropIndex(
                name: "IX_Appointments_AppointmentDate_TimeSlotId_ServiceProviderId",
                table: "Appointments");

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
                value: new DateTime(2026, 2, 23, 18, 36, 26, 149, DateTimeKind.Local).AddTicks(5804));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 2L,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 18, 36, 26, 149, DateTimeKind.Local).AddTicks(5821));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 3L,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 18, 36, 26, 149, DateTimeKind.Local).AddTicks(5822));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 4L,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 18, 36, 26, 149, DateTimeKind.Local).AddTicks(5823));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 5L,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 18, 36, 26, 149, DateTimeKind.Local).AddTicks(5824));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 6L,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 18, 36, 26, 149, DateTimeKind.Local).AddTicks(5825));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 7L,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 18, 36, 26, 149, DateTimeKind.Local).AddTicks(5826));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 8L,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 18, 36, 26, 149, DateTimeKind.Local).AddTicks(5827));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 9L,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 18, 36, 26, 149, DateTimeKind.Local).AddTicks(5828));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 10L,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 18, 36, 26, 149, DateTimeKind.Local).AddTicks(5829));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 11L,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 18, 36, 26, 149, DateTimeKind.Local).AddTicks(5830));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 12L,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 18, 36, 26, 149, DateTimeKind.Local).AddTicks(5831));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 13L,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 18, 36, 26, 149, DateTimeKind.Local).AddTicks(5832));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 14L,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 18, 36, 26, 149, DateTimeKind.Local).AddTicks(5857));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 15L,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 18, 36, 26, 149, DateTimeKind.Local).AddTicks(5858));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 16L,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 18, 36, 26, 149, DateTimeKind.Local).AddTicks(5859));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 17L,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 18, 36, 26, 149, DateTimeKind.Local).AddTicks(5860));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 18L,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 18, 36, 26, 149, DateTimeKind.Local).AddTicks(5861));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 19L,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 18, 36, 26, 149, DateTimeKind.Local).AddTicks(5862));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 20L,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 18, 36, 26, 149, DateTimeKind.Local).AddTicks(5863));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 21L,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 18, 36, 26, 149, DateTimeKind.Local).AddTicks(5864));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 22L,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 18, 36, 26, 149, DateTimeKind.Local).AddTicks(5865));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 23L,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 18, 36, 26, 149, DateTimeKind.Local).AddTicks(5865));

            migrationBuilder.UpdateData(
                table: "PetBreeds",
                keyColumn: "Id",
                keyValue: 24L,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 18, 36, 26, 149, DateTimeKind.Local).AddTicks(5868));

            migrationBuilder.UpdateData(
                table: "PetSpecies",
                keyColumn: "Id",
                keyValue: 1L,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 18, 36, 26, 150, DateTimeKind.Local).AddTicks(3905));

            migrationBuilder.UpdateData(
                table: "PetSpecies",
                keyColumn: "Id",
                keyValue: 2L,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 18, 36, 26, 150, DateTimeKind.Local).AddTicks(3909));

            migrationBuilder.UpdateData(
                table: "PetSpecies",
                keyColumn: "Id",
                keyValue: 3L,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 18, 36, 26, 150, DateTimeKind.Local).AddTicks(3911));

            migrationBuilder.UpdateData(
                table: "PetSpecies",
                keyColumn: "Id",
                keyValue: 4L,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 18, 36, 26, 150, DateTimeKind.Local).AddTicks(3912));

            migrationBuilder.UpdateData(
                table: "PetSpecies",
                keyColumn: "Id",
                keyValue: 5L,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 18, 36, 26, 150, DateTimeKind.Local).AddTicks(3913));

            migrationBuilder.UpdateData(
                table: "PetSpecies",
                keyColumn: "Id",
                keyValue: 6L,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 18, 36, 26, 150, DateTimeKind.Local).AddTicks(3914));

            migrationBuilder.UpdateData(
                table: "PetSpecies",
                keyColumn: "Id",
                keyValue: 7L,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 18, 36, 26, 150, DateTimeKind.Local).AddTicks(3915));

            migrationBuilder.UpdateData(
                table: "PetSpecies",
                keyColumn: "Id",
                keyValue: 8L,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 18, 36, 26, 150, DateTimeKind.Local).AddTicks(3916));

            migrationBuilder.UpdateData(
                table: "TimeSlot",
                keyColumn: "Id",
                keyValue: 1L,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 18, 36, 26, 155, DateTimeKind.Local).AddTicks(5219));

            migrationBuilder.UpdateData(
                table: "TimeSlot",
                keyColumn: "Id",
                keyValue: 2L,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 18, 36, 26, 155, DateTimeKind.Local).AddTicks(5227));

            migrationBuilder.UpdateData(
                table: "TimeSlot",
                keyColumn: "Id",
                keyValue: 3L,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 18, 36, 26, 155, DateTimeKind.Local).AddTicks(5229));

            migrationBuilder.UpdateData(
                table: "TimeSlot",
                keyColumn: "Id",
                keyValue: 4L,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 18, 36, 26, 155, DateTimeKind.Local).AddTicks(5230));

            migrationBuilder.UpdateData(
                table: "TimeSlot",
                keyColumn: "Id",
                keyValue: 5L,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 18, 36, 26, 155, DateTimeKind.Local).AddTicks(5231));

            migrationBuilder.UpdateData(
                table: "TimeSlot",
                keyColumn: "Id",
                keyValue: 6L,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 18, 36, 26, 155, DateTimeKind.Local).AddTicks(5305));

            migrationBuilder.UpdateData(
                table: "TimeSlot",
                keyColumn: "Id",
                keyValue: 7L,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 18, 36, 26, 155, DateTimeKind.Local).AddTicks(5306));

            migrationBuilder.UpdateData(
                table: "TimeSlot",
                keyColumn: "Id",
                keyValue: 8L,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 18, 36, 26, 155, DateTimeKind.Local).AddTicks(5307));

            migrationBuilder.UpdateData(
                table: "TimeSlot",
                keyColumn: "Id",
                keyValue: 9L,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 18, 36, 26, 155, DateTimeKind.Local).AddTicks(5309));

            migrationBuilder.AddForeignKey(
                name: "FK_Appointments_AspNetUsers_AppUserId",
                table: "Appointments",
                column: "AppUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Appointments_Customers_CustomerId",
                table: "Appointments",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Appointments_ServiceProvider_ServiceProviderId",
                table: "Appointments",
                column: "ServiceProviderId",
                principalTable: "ServiceProvider",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Appointments_TimeSlot_TimeSlotId",
                table: "Appointments",
                column: "TimeSlotId",
                principalTable: "TimeSlot",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
