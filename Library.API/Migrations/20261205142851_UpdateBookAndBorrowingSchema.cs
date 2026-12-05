using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Library.API.Migrations
{
    /// <inheritdoc />
    public partial class UpdateBookAndBorrowingSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.Sql(@"
                IF EXISTS (SELECT 1 FROM BorrowBooks)
                    THROW 50001, 'Existing borrowing records require manual book mapping before migration.', 1;
            ");

            migrationBuilder.DropForeignKey(
                name: "FK_BorrowBooks_AspNetUsers_UserId",
                table: "BorrowBooks");

            migrationBuilder.DropForeignKey(
                name: "FK_BorrowBooks_Authors_AuthorId",
                table: "BorrowBooks");

            migrationBuilder.RenameColumn(
                name: "AuthorId",
                table: "BorrowBooks",
                newName: "BookId");

            migrationBuilder.RenameIndex(
                name: "IX_BorrowBooks_AuthorId",
                table: "BorrowBooks",
                newName: "IX_BorrowBooks_BookId");

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "BorrowBooks",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ISBN",
                table: "Books",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("33ba8148-7cb0-41c8-94b6-578186f8e46f"),
                column: "ISBN",
                value: "2098");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("8b6d96a3-4344-4012-87d4-2a791c4b7c96"),
                column: "ISBN",
                value: "2097");

            migrationBuilder.AddForeignKey(
                name: "FK_BorrowBooks_AspNetUsers_UserId",
                table: "BorrowBooks",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BorrowBooks_Books_BookId",
                table: "BorrowBooks",
                column: "BookId",
                principalTable: "Books",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.Sql(@"
                IF EXISTS (SELECT 1 FROM BorrowBooks)
                    THROW 50002, 'Existing borrowing records require manual author mapping before rollback.', 1;

                IF EXISTS (
                    SELECT 1 FROM Books
                    WHERE ISBN IS NULL
                    OR TRY_CONVERT(int, ISBN) IS NULL
                    OR CONVERT(nvarchar(max), TRY_CONVERT(int, ISBN)) <> ISBN
                )
                    THROW 50003, 'Existing ISBN values cannot be safely converted to integers.', 1;
            ");

            migrationBuilder.DropForeignKey(
                name: "FK_BorrowBooks_AspNetUsers_UserId",
                table: "BorrowBooks");

            migrationBuilder.DropForeignKey(
                name: "FK_BorrowBooks_Books_BookId",
                table: "BorrowBooks");

            migrationBuilder.RenameColumn(
                name: "BookId",
                table: "BorrowBooks",
                newName: "AuthorId");

            migrationBuilder.RenameIndex(
                name: "IX_BorrowBooks_BookId",
                table: "BorrowBooks",
                newName: "IX_BorrowBooks_AuthorId");

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "BorrowBooks",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<int>(
                name: "ISBN",
                table: "Books",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("33ba8148-7cb0-41c8-94b6-578186f8e46f"),
                column: "ISBN",
                value: 2098);

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("8b6d96a3-4344-4012-87d4-2a791c4b7c96"),
                column: "ISBN",
                value: 2097);

            migrationBuilder.AddForeignKey(
                name: "FK_BorrowBooks_AspNetUsers_UserId",
                table: "BorrowBooks",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BorrowBooks_Authors_AuthorId",
                table: "BorrowBooks",
                column: "AuthorId",
                principalTable: "Authors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
