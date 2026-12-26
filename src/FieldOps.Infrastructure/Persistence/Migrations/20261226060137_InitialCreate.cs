using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FieldOps.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261226060137_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Customers",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                PhoneNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                IsActive = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Customers", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Employees",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                EmployeeNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                PhoneNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                IsActive = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Employees", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Vehicles",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                RegistrationNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                Make = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Model = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                ManufacturingYear = table.Column<int>(type: "int", nullable: true),
                IsActive = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Vehicles", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ServiceLocations",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CustomerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                AddressLine1 = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                AddressLine2 = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                City = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Region = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                PostalCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                Country = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                SiteContactName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                SiteContactPhone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                IsActive = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ServiceLocations", x => x.Id);
                table.ForeignKey(
                    name: "FK_ServiceLocations_Customers_CustomerId",
                    column: x => x.CustomerId,
                    principalTable: "Customers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ServiceOrders",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CustomerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ServiceLocationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                OrderNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                ScheduledStart = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                Status = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ServiceOrders", x => x.Id);
                table.ForeignKey(
                    name: "FK_ServiceOrders_Customers_CustomerId",
                    column: x => x.CustomerId,
                    principalTable: "Customers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_ServiceOrders_ServiceLocations_ServiceLocationId",
                    column: x => x.ServiceLocationId,
                    principalTable: "ServiceLocations",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "FieldOperations",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ServiceOrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                StartedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                CompletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CancelledAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                Notes = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                Status = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_FieldOperations", x => x.Id);
                table.ForeignKey(
                    name: "FK_FieldOperations_Employees_EmployeeId",
                    column: x => x.EmployeeId,
                    principalTable: "Employees",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_FieldOperations_ServiceOrders_ServiceOrderId",
                    column: x => x.ServiceOrderId,
                    principalTable: "ServiceOrders",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ServiceAssignments",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ServiceOrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                VehicleId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                AssignedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                CancelledAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                Status = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ServiceAssignments", x => x.Id);
                table.ForeignKey(
                    name: "FK_ServiceAssignments_Employees_EmployeeId",
                    column: x => x.EmployeeId,
                    principalTable: "Employees",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_ServiceAssignments_ServiceOrders_ServiceOrderId",
                    column: x => x.ServiceOrderId,
                    principalTable: "ServiceOrders",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_ServiceAssignments_Vehicles_VehicleId",
                    column: x => x.VehicleId,
                    principalTable: "Vehicles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "CustomerSignOffs",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                FieldOperationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                SignerName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                SignerEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                SignatureStorageReference = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                SignedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                IsActive = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CustomerSignOffs", x => x.Id);
                table.ForeignKey(
                    name: "FK_CustomerSignOffs_FieldOperations_FieldOperationId",
                    column: x => x.FieldOperationId,
                    principalTable: "FieldOperations",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "OperationEvidence",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                FieldOperationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                EvidenceType = table.Column<int>(type: "int", nullable: false),
                FileName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                ContentType = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                FileSizeBytes = table.Column<long>(type: "bigint", nullable: false),
                StorageReference = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                CapturedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_OperationEvidence", x => x.Id);
                table.ForeignKey(
                    name: "FK_OperationEvidence_FieldOperations_FieldOperationId",
                    column: x => x.FieldOperationId,
                    principalTable: "FieldOperations",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "OperationMeasurements",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                FieldOperationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Value = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                Unit = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                MeasuredAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_OperationMeasurements", x => x.Id);
                table.ForeignKey(
                    name: "FK_OperationMeasurements_FieldOperations_FieldOperationId",
                    column: x => x.FieldOperationId,
                    principalTable: "FieldOperations",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Customers_Code",
            table: "Customers",
            column: "Code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_CustomerSignOffs_FieldOperationId",
            table: "CustomerSignOffs",
            column: "FieldOperationId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Employees_EmployeeNumber",
            table: "Employees",
            column: "EmployeeNumber",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_FieldOperations_EmployeeId",
            table: "FieldOperations",
            column: "EmployeeId");

        migrationBuilder.CreateIndex(
            name: "IX_FieldOperations_ServiceOrderId",
            table: "FieldOperations",
            column: "ServiceOrderId");

        migrationBuilder.CreateIndex(
            name: "IX_FieldOperations_Status",
            table: "FieldOperations",
            column: "Status");

        migrationBuilder.CreateIndex(
            name: "IX_OperationEvidence_FieldOperationId",
            table: "OperationEvidence",
            column: "FieldOperationId");

        migrationBuilder.CreateIndex(
            name: "IX_OperationMeasurements_FieldOperationId",
            table: "OperationMeasurements",
            column: "FieldOperationId");

        migrationBuilder.CreateIndex(
            name: "IX_ServiceAssignments_EmployeeId",
            table: "ServiceAssignments",
            column: "EmployeeId");

        migrationBuilder.CreateIndex(
            name: "IX_ServiceAssignments_ServiceOrderId",
            table: "ServiceAssignments",
            column: "ServiceOrderId");

        migrationBuilder.CreateIndex(
            name: "IX_ServiceAssignments_VehicleId",
            table: "ServiceAssignments",
            column: "VehicleId");

        migrationBuilder.CreateIndex(
            name: "IX_ServiceLocations_CustomerId",
            table: "ServiceLocations",
            column: "CustomerId");

        migrationBuilder.CreateIndex(
            name: "IX_ServiceOrders_CustomerId",
            table: "ServiceOrders",
            column: "CustomerId");

        migrationBuilder.CreateIndex(
            name: "IX_ServiceOrders_OrderNumber",
            table: "ServiceOrders",
            column: "OrderNumber",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ServiceOrders_ServiceLocationId",
            table: "ServiceOrders",
            column: "ServiceLocationId");

        migrationBuilder.CreateIndex(
            name: "IX_ServiceOrders_Status",
            table: "ServiceOrders",
            column: "Status");

        migrationBuilder.CreateIndex(
            name: "IX_Vehicles_RegistrationNumber",
            table: "Vehicles",
            column: "RegistrationNumber",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "CustomerSignOffs");

        migrationBuilder.DropTable(
            name: "OperationEvidence");

        migrationBuilder.DropTable(
            name: "OperationMeasurements");

        migrationBuilder.DropTable(
            name: "ServiceAssignments");

        migrationBuilder.DropTable(
            name: "FieldOperations");

        migrationBuilder.DropTable(
            name: "Vehicles");

        migrationBuilder.DropTable(
            name: "Employees");

        migrationBuilder.DropTable(
            name: "ServiceOrders");

        migrationBuilder.DropTable(
            name: "ServiceLocations");

        migrationBuilder.DropTable(
            name: "Customers");
    }
}
