using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AutoRent.Services.Migrations
{
    /// <inheritdoc />
    public partial class AddVehicles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Vehicles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    DailyPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    RegistrationNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    FuelTypeId = table.Column<int>(type: "int", nullable: false),
                    TransmissionTypeId = table.Column<int>(type: "int", nullable: false),
                    Seats = table.Column<int>(type: "int", nullable: true),
                    CapacityKg = table.Column<int>(type: "int", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    PickupLocationId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vehicles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Vehicles_FuelTypes_FuelTypeId",
                        column: x => x.FuelTypeId,
                        principalTable: "FuelTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Vehicles_PickupLocations_PickupLocationId",
                        column: x => x.PickupLocationId,
                        principalTable: "PickupLocations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Vehicles_TransmissionTypes_TransmissionTypeId",
                        column: x => x.TransmissionTypeId,
                        principalTable: "TransmissionTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Vehicles_VehicleCategories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "VehicleCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VehicleImages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VehicleId = table.Column<int>(type: "int", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ContentType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Base64Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsPrimary = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleImages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VehicleImages_Vehicles_VehicleId",
                        column: x => x.VehicleId,
                        principalTable: "Vehicles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Vehicles",
                columns: new[] { "Id", "CapacityKg", "CategoryId", "CreatedAt", "DailyPrice", "Description", "FuelTypeId", "Name", "PickupLocationId", "RegistrationNumber", "Seats", "Status", "TransmissionTypeId" },
                values: new object[,]
                {
                    { 1, null, 1, new DateTime(2026, 3, 9, 0, 0, 0, 0, DateTimeKind.Utc), 45m, "Compact hatchback for city and highway trips.", 1, "Volkswagen Golf", 1, "A12-J-123", 5, 1, 1 },
                    { 2, null, 2, new DateTime(2026, 3, 9, 0, 0, 0, 0, DateTimeKind.Utc), 55m, "Reliable compact sedan with hybrid drive.", 3, "Toyota Corolla", 2, "A23-E-456", 5, 1, 2 },
                    { 3, null, 2, new DateTime(2026, 3, 9, 0, 0, 0, 0, DateTimeKind.Utc), 60m, "Spacious compact car for longer rentals.", 2, "Skoda Octavia", 3, "E45-M-789", 5, 1, 1 },
                    { 4, null, 3, new DateTime(2026, 3, 9, 0, 0, 0, 0, DateTimeKind.Utc), 85m, "SUV with extra luggage space.", 2, "Hyundai Tucson", 4, "A67-K-321", 5, 1, 2 },
                    { 5, null, 4, new DateTime(2026, 3, 9, 0, 0, 0, 0, DateTimeKind.Utc), 95m, "Passenger van for groups and airport transfers.", 2, "Mercedes Vito", 1, "J12-A-654", 8, 1, 1 },
                    { 6, 2500, 5, new DateTime(2026, 3, 9, 0, 0, 0, 0, DateTimeKind.Utc), 120m, "Warehouse forklift with 2500 kg capacity.", 2, "Toyota 8FG", 2, "WH-FL-001", null, 3, 2 },
                    { 7, 1700, 6, new DateTime(2026, 3, 9, 0, 0, 0, 0, DateTimeKind.Utc), 180m, "Light excavator for small construction jobs.", 2, "CAT 301.7", 3, "EX-CAT-017", null, 1, 1 },
                    { 8, null, 1, new DateTime(2026, 3, 9, 0, 0, 0, 0, DateTimeKind.Utc), 40m, "Economy hatchback currently on rent.", 1, "Renault Clio", 5, "A89-T-111", 5, 2, 1 },
                    { 9, null, 2, new DateTime(2026, 3, 9, 0, 0, 0, 0, DateTimeKind.Utc), 70m, "Comfortable compact car for business trips.", 2, "Volkswagen Passat", 6, "A34-B-222", 5, 1, 2 },
                    { 10, null, 2, new DateTime(2026, 3, 9, 0, 0, 0, 0, DateTimeKind.Utc), 110m, "Electric compact sedan.", 4, "Tesla Model 3", 2, "A56-C-333", 5, 1, 2 },
                    { 11, null, 4, new DateTime(2026, 3, 9, 0, 0, 0, 0, DateTimeKind.Utc), 90m, "Cargo van currently in service.", 2, "Ford Transit", 4, "A78-D-444", 3, 3, 1 },
                    { 12, null, 3, new DateTime(2026, 3, 9, 0, 0, 0, 0, DateTimeKind.Utc), 80m, "Hybrid SUV for mixed city and mountain roads.", 3, "Kia Sportage", 5, "A90-E-555", 5, 1, 2 }
                });

            migrationBuilder.InsertData(
                table: "VehicleImages",
                columns: new[] { "Id", "Base64Content", "ContentType", "CreatedAt", "FileName", "IsPrimary", "VehicleId" },
                values: new object[,]
                {
                    { 1, "iVBORw0KGgoAAAANSUhEUgAAAHgAAABQCAYAAADSm7GJAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAG3SURBVHhe7dg9bsIwAEBhjtMr0asw5RaMHbhAJU6A2JG4ASydcwJX+WnlxImEI0jdpxfpDVhOlk+OHTZv7x/BuG3GA8ZKYHgCwxMYnsDwBIYnMDyB4QkMT2B4AsMTGJ7A8ASGJzA8geEJDE9geALDExiewPAEhicwPIHhCQxPYHgCwxMYnsDwBIYnMDyB4f0ZcHUJIVxOw/HdNdxDd5336T2WX0HAp3AW9umVA9yu3jocdulcW57A8BYBb491v1M2Vx0O+wmc/S2a01y3UEXPiIGHz0vn2vKygTuMGKDbO1voHribMwRvQaP7XMHrlAk8cxAa4MzM6cfvx8/2t8DrlAc8hxCPz80ZoQq8TguAJ/ZHgYttAfDE67c9UD32iv4ZF3id8oAnDktZh6yva9jGvwV+ednATR1y9EkzgZN8+kS4v88Q+OUtAk4Sp9ieAtyu1tEKtTLKBq4uo5Xa/2OVHqqshLKBk71V3KLLBrb/lcDwBIYnMDyB4QkMT2B4AsMTGJ7A8ASGJzA8geEJDE9geALDExiewPAEhicwPIHhCQxPYHgCwxMYnsDwBIYnMDyB4QkMT2B43+cUnZdZTZpiAAAAAElFTkSuQmCC", "image/png", new DateTime(2026, 3, 9, 0, 0, 0, 0, DateTimeKind.Utc), "golf.png", true, 1 },
                    { 2, "iVBORw0KGgoAAAANSUhEUgAAAHgAAABQCAYAAADSm7GJAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAHWSURBVHhe7dfBjYJAGEBha7IhqqEWGrABL1wtwKMHC7CAfyNIMgwMCHvy8UxezMw4ZMMnyJ4u53MYt1M+YawEhicwPIHhCQxPYHgCwxMYnsDwBIYnMDyB4QkMT2B4AsMTGJ7A8ASGJzA8geEJDE9geALDExiewPAEhicwPIHhCQxPYHgCwxMY3k8B39qIaOvi2KYJDE9geALD2wdcv89s8no0cS2tRRu3ZO+A0r1HxKupysct7C2NL+c6ngv7j9hm4GvzeIvGvRrmqri3PfB07YOQnOgB9lmvHbewdwH42rTT/emX74BtBO6vkBxnea2fH67U+ZO+Ye8C8KTujnDsq3gbcNXEK7vKvllLIWZRdu7Nx+/6O0H6EngyWayDKJywnUj/2Tsef35/J88Dhb/3IG0DLt5Kl9bG8znS3GdK8/ne0XgOc27uYG0EnnsY+uIhK7mqcqTycdf3jsbdXSD9kgxP1AJPJtfKf+fSf3XytfyBKkdaOu7a3nw83t/GzSt4H7D9TgLDExiewPAEhicwPIHhCQxPYHgCwxMYnsDwBIYnMDyB4QkMT2B4AsMTGJ7A8ASGJzA8geEJDE9geALDExiewPAEhicwPIHhCQxPYHgCwxMY3h/ANHxcmkuo4wAAAABJRU5ErkJggg==", "image/png", new DateTime(2026, 3, 9, 0, 0, 0, 0, DateTimeKind.Utc), "corolla.png", true, 2 },
                    { 3, "iVBORw0KGgoAAAANSUhEUgAAAHgAAABQCAYAAADSm7GJAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAIhSURBVHhe7dbNbepAFEDh1JQiXhtUwD4NsI6UJpCyoAZWLFwADURZUcR98l+efWeMcKREescH6SwYhiHyF4/n6fnlTxi3pzxgrASGJzA8geEJDE9geALDExiewPAEhicwPIHhCQxPYHgCwxMYnsDwBIYnMDyB4QkMT2B4AsMTGJ7A8ASGJzA8geEJDE9geALDExgeAvhwjYjbKXaVz7aewPB+H/i9iYgmDnncfiSB4X0PuEOavipgec7tFMd2K529xu+9xqU6Pmy/19f0N+zjeIv4OO8X5iyvt7VWA+/OnxHxGce3f2PdBZ5cxHLOPo7X4RlZuYN356Zcb3ymVubnsQx8d72NtRK4vzMu7/Xx/o5amjNUA8vN5pTrZdD8vuiR34S2DvjtFB/p7h37ush35nQtXOz+rq9vq91nX4AteGUHScD31ttSPwR852IWwMPzcrqF5jnTNdvP0nY7B35gvQ21DriyXZbjS3OG8sXO76tj/aGqXbPFHA9XYzPg4rsLYxtpJXDtAFUeYso5k0NW3gW699N/iPEEXEG6NnHJ4xn40fU20mrgtuL5Vjmh5jnTu64/dbev/qLP5zZxqN5xA1TlMJWfwY+tt42+BWz/TwLDExiewPAEhicwPIHhCQxPYHgCwxMYnsDwBIYnMDyB4QkMT2B4AsMTGJ7A8ASGJzA8geEJDE9geALDExiewPAEhicwPIHhCQxPYHgCwxMY3l+nt8C3QoMMUQAAAABJRU5ErkJggg==", "image/png", new DateTime(2026, 3, 9, 0, 0, 0, 0, DateTimeKind.Utc), "octavia.png", true, 3 },
                    { 4, "iVBORw0KGgoAAAANSUhEUgAAAHgAAABQCAYAAADSm7GJAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAHMSURBVHhe7dcBToMwAEDRnWSX6nk4DFfhKFykBkqlLXQONYv+fZOfmG5FwqMVbvf7PRq3WztgrASGJzA8geEJDE9geALDExiewPAEhicwPIHhCQxPYHgCwxMYnsDwBIYnMDyB4QkMT2B4AsMTGJ7A8ASGJzA8geEJDE9geALDExiewPAEhncdeJhijFMc2nH7kwkM7xLwalv9LNAhjnOM01B/NyyD8xhDeYz2APnzMMb5bLw3r7nB0j03pL/Z+c67dgl47bCCnwNOF3+OYyjmTcvnQ0w+7XhvXr7R9nPI/vMYqnNa0A/n/2a9CLhFLFpXbw2415uXxjPoekqnq95V/Brgh4jF1t+uuAfz8rbc/v7Z4TzfsxcCf3Wxt221hBb4x/0a8P7/L1Vvm72t9qQ0cUPtzavHBe53HfhkVaUHoeJi5j33mYesMMapvDkamOO89uYR+FHXgavXpXwBi+1122Lbp+il+jVmW/XtK9IJSjuvPa7A/b4FbP8ngeEJDE9geALDExiewPAEhicwPIHhCQxPYHgCwxMYnsDwBIYnMDyB4QkMT2B4AsMTGJ7A8ASGJzA8geEJDE9geALDExiewPAEhicwPIHhCQzvA2WG+nqCokCIAAAAAElFTkSuQmCC", "image/png", new DateTime(2026, 3, 9, 0, 0, 0, 0, DateTimeKind.Utc), "tucson.png", true, 4 },
                    { 5, "iVBORw0KGgoAAAANSUhEUgAAAHgAAABQCAYAAADSm7GJAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAGrSURBVHhe7djNbcJAFABh6uScLnykCZ+owge6sKjCdPEi/yTA7pLIZiHKaJBGgmfM5fOubHb7/UcYt106MFYCwxMYnsDwBIYnMDyB4QkMT2B4AsMTGJ7A8ASGJzA8geEJDE9geALDExiewPAEhicwPIHhCQxPYHgCwxMYnsDwBIYnMDyB4QkMrzpw20fEcIqmcMzen8DwqgNnteeIOEebzu0tCQxvFfC0/fbHZH6IbogYukP2nen93esGeoJ/cMyqtQq4uBqTWXYRFM5puktEXKJrrrP5YhC5duuA98eY/NrrLAVNP+fA+W/czr92AqvTSuBl9X0DjiiFlfgTcHOKITnn4bn2dKuBZ6AFbMRLHokyJIH/tPXAy03VuMWOIOmWmiGlwL9s0fncnmkD8ILWn6Mv3BRlwIUV+/Amyz9IqrcNeFltpe00A757XLpeEDPyzUvcl7QR2P5LAsMTGJ7A8ASGJzA8geEJDE9geALDExiewPAEhicwPIHhCQxPYHgCwxMYnsDwBIYnMDyB4QkMT2B4AsMTGJ7A8ASGJzA8geEJDE9geALDExjeJ22b+P2F/GxNAAAAAElFTkSuQmCC", "image/png", new DateTime(2026, 3, 9, 0, 0, 0, 0, DateTimeKind.Utc), "vito.png", true, 5 },
                    { 6, "iVBORw0KGgoAAAANSUhEUgAAAHgAAABQCAYAAADSm7GJAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAIESURBVHhe7djBbcIwGEDhTtKlOg+7lBFYgRG4cQy3HnPj5qomAfPbKQrk0L48pKfKNqFWvgZC3w6f78m4vcUJYyUwPIHhCQxPYHgCwxMYnsDwBIYnMDyB4QkMT2B4AsMTGJ7A8ASGJzA8geEJDE9geALDExiewPAEhicwPIHhCQxPYHgCwxMYnsDwngPebdM5XR79vrE+o65LKXWban5qPY/7bTqWz1twP7SeAN6kfsETGQFjcb0GXnY/tOYD56vllL52jbUnioCxR+vN/ez3KaV96uJzV5jA8GYBHw+n4ZNufBQnMZ/UibUCKv9MKZ0PH3fz8XdMrZfj1n764fXLuTVDzwLONa6Yy4m+n7tA3k7uCBs/K+8A8x9J43UmgKf24xV8awHgqZucy/zdlRjvfkuw4R0gvk4EjeN6PwKXvQ4cx0UlRgVTPqc/5a85Ebd1XBw3f7/A1/4U8Hi1V+sCP93rwA/eosf5CmboOj/8syIix+PiuN6PwGULAP9yk1V85lYwrfkGcjwujlv7ac6ttEWAf6q+soQbqgpman78ujUcH9fjeGo/+Xn5se4reT6w/asEhicwPIHhCQxPYHgCwxMYnsDwBIYnMDyB4QkMT2B4AsMTGJ7A8ASGJzA8geEJDE9geALDExiewPAEhicwPIHhCQxPYHgCwxMYnsDwBIYnMLxvlTTi5Iou9rgAAAAASUVORK5CYII=", "image/png", new DateTime(2026, 3, 9, 0, 0, 0, 0, DateTimeKind.Utc), "forklift.png", true, 6 },
                    { 7, "iVBORw0KGgoAAAANSUhEUgAAAHgAAABQCAYAAADSm7GJAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAJPSURBVHhe7ZYxjsIwEEU5xF6Lq2zPFTjEVhyDIuW2iJIKiQqJlnZWCZjY40kIVMvLj/SKjDPBzPM4Xvx+f5ngsvABwUKC4UgwHAmGI8FwJBiOBMORYDgSDEeC4UgwHAmGI8FwJBiOBMORYDgSDEeC4UgwHAmGI8FwJBiOBMORYDgSDEeC4UgwHAmGI8FwJBiOBMORYDgSDEeC4cxH8KYxs8YOPg5HguG8JXi3PVp+XTZ5/GintX82K2xX6Ow6/9iuG1vZpRjocw57M9uv3DyWdjqbXbfL+/2T/IGxaj5uEaTfTu/of+8zeFlwJWz9Y9dMciGjG+uF1wtgaaf9TfBu2xQLo3tPkh91n4uN5gfPx/NJi6FeHOn/fRovCm67pCxISyw17rDJhSqE1LlxVw/lB/fBO/N4mne1UD6M1wTfuzW8siI8tvC8MK6bI/zWX3boMRMaL7Sx/ErwyHzyxfN0If1z3hAcF6UgfdcqwW6bfXD/fo5tqXl+O1Z01YR8fz/yX+YreHBb88+8uEX74oex2/va/LboxWGnejaI+fvB+ZTxmQlOhw5/Uk4HnJuER0G6ok44ZLmDWn8iDqTtG7v4+JT8oGPr+dTf3NkJbkkny8eVb2eu+D7mv5OpE8t4Y4eq41ru4oKCT8nv5z08H3+gmqVg8TlIMBwJhiPBcCQYjgTDkWA4EgxHguFIMBwJhiPBcCQYjgTDkWA4EgxHguFIMBwJhiPBcCQYjgTDkWA4EgxHguFIMBwJhiPBcCQYjgTDkWA4EgxHguFIMBwJhvMHGq0PR+BtiDAAAAAASUVORK5CYII=", "image/png", new DateTime(2026, 3, 9, 0, 0, 0, 0, DateTimeKind.Utc), "excavator.png", true, 7 },
                    { 8, "iVBORw0KGgoAAAANSUhEUgAAAHgAAABQCAYAAADSm7GJAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAF/SURBVHhe7djBbYNAEEBRV+duqIU+cuDuDiwKcAWmATcwUYKthAGsLFli5esjvcOuGC5fXq18OB7fQlyHvCEWA8MZGM7AcAaGMzCcgeEMDGdgOAPDGRjOwHAGhjMwnIHhDAxnYDgDwxkYzsBwBoYzMJyB4QwMZ2A4A8MZGM7AcAaGMzCcgeEMDFc1cNtHRH+erodLNAvv6m8YGG7XwHo9A8NtC9xeY/Lcj+EcOK8XZ+Mabf6+qikO3HS3iLhF1zz2TtH1Pws8n72/Y+TdFAY+x2ezNu+PctDpem123B+60+x7+r2ywM0lhvQL/O5p4CezeU71bAi8fpzmUAZ+vbLAq8fsKIcqOaLn+6qhMPDSRanCJcs/Q3ZTHPjDGOrreVyQctC8Xpo17r42Bdb/YWA4A8MZGM7AcAaGMzCcgeEMDGdgOAPDGRjOwHAGhjMwnIHhDAxnYDgDwxkYzsBwBoYzMJyB4QwMZ2A4A8MZGM7AcAaGMzCcgeEMDGdgOAPDvQMrNlEKqZb46AAAAABJRU5ErkJggg==", "image/png", new DateTime(2026, 3, 9, 0, 0, 0, 0, DateTimeKind.Utc), "clio.png", true, 8 },
                    { 9, "iVBORw0KGgoAAAANSUhEUgAAAHgAAABQCAYAAADSm7GJAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAIhSURBVHhe7dbNbepAFEDh1JQiXhtUwD4NsI6UJpCyoAZWLFwADURZUcR98l+efWeMcKREescH6SwYhiHyF4/n6fnlTxi3pzxgrASGJzA8geEJDE9geALDExiewPAEhicwPIHhCQxPYHgCwxMYnsDwBIYnMDyB4QkMT2B4AsMTGJ7A8ASGJzA8geEJDE9geALDExgeAvhwjYjbKXaVz7aewPB+H/i9iYgmDnncfiSB4X0PuEOavipgec7tFMd2K529xu+9xqU6Pmy/19f0N+zjeIv4OO8X5iyvt7VWA+/OnxHxGce3f2PdBZ5cxHLOPo7X4RlZuYN356Zcb3ymVubnsQx8d72NtRK4vzMu7/Xx/o5amjNUA8vN5pTrZdD8vuiR34S2DvjtFB/p7h37ush35nQtXOz+rq9vq91nX4AteGUHScD31ttSPwR852IWwMPzcrqF5jnTNdvP0nY7B35gvQ21DriyXZbjS3OG8sXO76tj/aGqXbPFHA9XYzPg4rsLYxtpJXDtAFUeYso5k0NW3gW699N/iPEEXEG6NnHJ4xn40fU20mrgtuL5Vjmh5jnTu64/dbev/qLP5zZxqN5xA1TlMJWfwY+tt42+BWz/TwLDExiewPAEhicwPIHhCQxPYHgCwxMYnsDwBIYnMDyB4QkMT2B4AsMTGJ7A8ASGJzA8geEJDE9geALDExiewPAEhicwPIHhCQxPYHgCwxMY3l+nt8C3QoMMUQAAAABJRU5ErkJggg==", "image/png", new DateTime(2026, 3, 9, 0, 0, 0, 0, DateTimeKind.Utc), "passat.png", true, 9 },
                    { 10, "iVBORw0KGgoAAAANSUhEUgAAAHgAAABQCAYAAADSm7GJAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAHWSURBVHhe7dfBjYJAGEBha7IhqqEWGrABL1wtwKMHC7CAfyNIMgwMCHvy8UxezMw4ZMMnyJ4u53MYt1M+YawEhicwPIHhCQxPYHgCwxMYnsDwBIYnMDyB4QkMT2B4AsMTGJ7A8ASGJzA8geEJDE9geALDExiewPAEhicwPIHhCQxPYHgCwxMY3k8B39qIaOvi2KYJDE9geALD2wdcv89s8no0cS2tRRu3ZO+A0r1HxKupysct7C2NL+c6ngv7j9hm4GvzeIvGvRrmqri3PfB07YOQnOgB9lmvHbewdwH42rTT/emX74BtBO6vkBxnea2fH67U+ZO+Ye8C8KTujnDsq3gbcNXEK7vKvllLIWZRdu7Nx+/6O0H6EngyWayDKJywnUj/2Tsef35/J88Dhb/3IG0DLt5Kl9bG8znS3GdK8/ne0XgOc27uYG0EnnsY+uIhK7mqcqTycdf3jsbdXSD9kgxP1AJPJtfKf+fSf3XytfyBKkdaOu7a3nw83t/GzSt4H7D9TgLDExiewPAEhicwPIHhCQxPYHgCwxMYnsDwBIYnMDyB4QkMT2B4AsMTGJ7A8ASGJzA8geEJDE9geALDExiewPAEhicwPIHhCQxPYHgCwxMY3h/ANHxcmkuo4wAAAABJRU5ErkJggg==", "image/png", new DateTime(2026, 3, 9, 0, 0, 0, 0, DateTimeKind.Utc), "tesla.png", true, 10 },
                    { 11, "iVBORw0KGgoAAAANSUhEUgAAAHgAAABQCAYAAADSm7GJAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAGrSURBVHhe7djNbcJAFABh6uScLnykCZ+owge6sKjCdPEi/yTA7pLIZiHKaJBGgmfM5fOubHb7/UcYt106MFYCwxMYnsDwBIYnMDyB4QkMT2B4AsMTGJ7A8ASGJzA8geEJDE9geALDExiewPAEhicwPIHhCQxPYHgCwxMYnsDwBIYnMDyB4QkMrzpw20fEcIqmcMzen8DwqgNnteeIOEebzu0tCQxvFfC0/fbHZH6IbogYukP2nen93esGeoJ/cMyqtQq4uBqTWXYRFM5puktEXKJrrrP5YhC5duuA98eY/NrrLAVNP+fA+W/czr92AqvTSuBl9X0DjiiFlfgTcHOKITnn4bn2dKuBZ6AFbMRLHokyJIH/tPXAy03VuMWOIOmWmiGlwL9s0fncnmkD8ILWn6Mv3BRlwIUV+/Amyz9IqrcNeFltpe00A757XLpeEDPyzUvcl7QR2P5LAsMTGJ7A8ASGJzA8geEJDE9geALDExiewPAEhicwPIHhCQxPYHgCwxMYnsDwBIYnMDyB4QkMT2B4AsMTGJ7A8ASGJzA8geEJDE9geALDExjeJ22b+P2F/GxNAAAAAElFTkSuQmCC", "image/png", new DateTime(2026, 3, 9, 0, 0, 0, 0, DateTimeKind.Utc), "transit.png", true, 11 },
                    { 12, "iVBORw0KGgoAAAANSUhEUgAAAHgAAABQCAYAAADSm7GJAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAHMSURBVHhe7dcBToMwAEDRnWSX6nk4DFfhKFykBkqlLXQONYv+fZOfmG5FwqMVbvf7PRq3WztgrASGJzA8geEJDE9geALDExiewPAEhicwPIHhCQxPYHgCwxMYnsDwBIYnMDyB4QkMT2B4AsMTGJ7A8ASGJzA8geEJDE9geALDExiewPAEhncdeJhijFMc2nH7kwkM7xLwalv9LNAhjnOM01B/NyyD8xhDeYz2APnzMMb5bLw3r7nB0j03pL/Z+c67dgl47bCCnwNOF3+OYyjmTcvnQ0w+7XhvXr7R9nPI/vMYqnNa0A/n/2a9CLhFLFpXbw2415uXxjPoekqnq95V/Brgh4jF1t+uuAfz8rbc/v7Z4TzfsxcCf3Wxt221hBb4x/0a8P7/L1Vvm72t9qQ0cUPtzavHBe53HfhkVaUHoeJi5j33mYesMMapvDkamOO89uYR+FHXgavXpXwBi+1122Lbp+il+jVmW/XtK9IJSjuvPa7A/b4FbP8ngeEJDE9geALDExiewPAEhicwPIHhCQxPYHgCwxMYnsDwBIYnMDyB4QkMT2B4AsMTGJ7A8ASGJzA8geEJDE9geALDExiewPAEhicwPIHhCQzvA2WG+nqCokCIAAAAAElFTkSuQmCC", "image/png", new DateTime(2026, 3, 9, 0, 0, 0, 0, DateTimeKind.Utc), "sportage.png", true, 12 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_VehicleImages_VehicleId",
                table: "VehicleImages",
                column: "VehicleId");

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_CategoryId",
                table: "Vehicles",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_FuelTypeId",
                table: "Vehicles",
                column: "FuelTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_PickupLocationId",
                table: "Vehicles",
                column: "PickupLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_RegistrationNumber",
                table: "Vehicles",
                column: "RegistrationNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_TransmissionTypeId",
                table: "Vehicles",
                column: "TransmissionTypeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "VehicleImages");

            migrationBuilder.DropTable(
                name: "Vehicles");
        }
    }
}
