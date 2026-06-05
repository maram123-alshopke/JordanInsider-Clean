using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JordanInsider.Migrations
{
    /// <inheritdoc />
    public partial class SyncSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "EventSubscriptions",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "Rating",
                table: "Drivers",
                type: "decimal(3,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(3,2)");

            migrationBuilder.AlterColumn<string>(
                name: "Location",
                table: "Drivers",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(120)",
                oldMaxLength: 120);

            migrationBuilder.AlterColumn<string>(
                name: "Languages",
                table: "Drivers",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "FullName",
                table: "Drivers",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(120)",
                oldMaxLength: 120);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Drivers",
                type: "datetime2(0)",
                precision: 0,
                nullable: true,
                defaultValueSql: "(sysutcdatetime())",
                oldClrType: typeof(DateTime),
                oldType: "datetime2(0)",
                oldPrecision: 0,
                oldDefaultValueSql: "(sysutcdatetime())");

            migrationBuilder.AddColumn<decimal>(
                name: "StartingTripPrice",
                table: "Drivers",
                type: "decimal(10,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TripPrice",
                table: "Drivers",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CancellationPolicy",
                table: "BookingRequests",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "CancelledAt",
                table: "BookingRequests",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "DepositAmount",
                table: "BookingRequests",
                type: "decimal(10,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "DepositStatus",
                table: "BookingRequests",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "Unpaid");

            migrationBuilder.AddColumn<string>(
                name: "PaymentReference",
                table: "BookingRequests",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PlatformCommission",
                table: "BookingRequests",
                type: "decimal(10,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "RefundStatus",
                table: "BookingRequests",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "NotRequested");

            migrationBuilder.AddColumn<decimal>(
                name: "TripPrice",
                table: "BookingRequests",
                type: "decimal(10,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "BookingRequests",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Comments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    Text = table.Column<string>(type: "nvarchar(1200)", maxLength: 1200, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DestinationId = table.Column<int>(type: "int", nullable: true),
                    ImageUrl = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: true),
                    EventId = table.Column<int>(type: "int", nullable: true),
                    IsUserVerified = table.Column<bool>(type: "bit", nullable: false),
                    ModerationStatus = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValue: "Pending"),
                    ModerationReason = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    TrustScore = table.Column<int>(type: "int", nullable: false),
                    HelpfulVotes = table.Column<int>(type: "int", nullable: false),
                    ReportCount = table.Column<int>(type: "int", nullable: false),
                    RewardPoints = table.Column<int>(type: "int", nullable: false),
                    SourceIpHash = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    UserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Comments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Comments_Destinations",
                        column: x => x.DestinationId,
                        principalTable: "Destinations",
                        principalColumn: "DestinationId",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Comments_Events",
                        column: x => x.EventId,
                        principalTable: "Events",
                        principalColumn: "EventId",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Comments_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateTable(
                name: "CurrencyExchangeOffices",
                columns: table => new
                {
                    CurrencyExchangeOfficeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    Area = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Latitude = table.Column<double>(type: "float", nullable: false),
                    Longitude = table.Column<double>(type: "float", nullable: false),
                    Rating = table.Column<decimal>(type: "decimal(3,2)", nullable: false),
                    WorkingHours = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    IsOpenNow = table.Column<bool>(type: "bit", nullable: false),
                    BaseCurrency = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    TargetCurrency = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    ExchangeRate = table.Column<decimal>(type: "decimal(10,4)", nullable: false),
                    ReliabilityScore = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    RateSource = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    RateUpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    MapUrl = table.Column<string>(type: "nvarchar(700)", maxLength: 700, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CurrencyExchangeOffices", x => x.CurrencyExchangeOfficeId);
                });

            migrationBuilder.CreateTable(
                name: "GroupTravelOpportunities",
                columns: table => new
                {
                    GroupTravelOpportunityId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(180)", maxLength: 180, nullable: false),
                    DestinationName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Interests = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Languages = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    TripDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AvailableSeats = table.Column<int>(type: "int", nullable: false),
                    PricePerPerson = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    OrganizerName = table.Column<string>(type: "nvarchar(140)", maxLength: 140, nullable: false),
                    ContactInfo = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    SourcePlatform = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    SourceName = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    SourceUrl = table.Column<string>(type: "nvarchar(700)", maxLength: 700, nullable: false),
                    RequiresConsentToShareContact = table.Column<bool>(type: "bit", nullable: false),
                    PrivacyNote = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GroupTravelOpportunities", x => x.GroupTravelOpportunityId);
                });

            migrationBuilder.CreateTable(
                name: "NewsletterSubscribers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SubscribedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NewsletterSubscribers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RewardPointTransactions",
                columns: table => new
                {
                    RewardPointTransactionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserEmail = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Points = table.Column<int>(type: "int", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    CommentId = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RewardPointTransactions", x => x.RewardPointTransactionId);
                    table.ForeignKey(
                        name: "FK_RewardPointTransactions_Comments",
                        column: x => x.CommentId,
                        principalTable: "Comments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_RewardPointTransactions_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateTable(
                name: "GroupTravelBookings",
                columns: table => new
                {
                    GroupTravelBookingId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GroupTravelOpportunityId = table.Column<int>(type: "int", nullable: false),
                    TravelerName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    ContactInfo = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    SeatsRequested = table.Column<int>(type: "int", nullable: false),
                    ConsentToShareContact = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GroupTravelBookings", x => x.GroupTravelBookingId);
                    table.ForeignKey(
                        name: "FK_GroupTravelBookings_GroupTravelOpportunities_GroupTravelOpportunityId",
                        column: x => x.GroupTravelOpportunityId,
                        principalTable: "GroupTravelOpportunities",
                        principalColumn: "GroupTravelOpportunityId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GroupTravelBookings_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_EventSubscriptions_UserId",
                table: "EventSubscriptions",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_BookingRequests_UserId",
                table: "BookingRequests",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_DestinationId",
                table: "Comments",
                column: "DestinationId");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_EventId",
                table: "Comments",
                column: "EventId");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_ModerationStatus",
                table: "Comments",
                column: "ModerationStatus");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_UserId",
                table: "Comments",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_GroupTravelBookings_GroupTravelOpportunityId",
                table: "GroupTravelBookings",
                column: "GroupTravelOpportunityId");

            migrationBuilder.CreateIndex(
                name: "IX_GroupTravelBookings_UserId",
                table: "GroupTravelBookings",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_RewardPointTransactions_CommentId",
                table: "RewardPointTransactions",
                column: "CommentId");

            migrationBuilder.CreateIndex(
                name: "IX_RewardPointTransactions_UserEmail",
                table: "RewardPointTransactions",
                column: "UserEmail");

            migrationBuilder.CreateIndex(
                name: "IX_RewardPointTransactions_UserId",
                table: "RewardPointTransactions",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_BookingRequests_Users_UserId",
                table: "BookingRequests",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_EventSubscriptions_Users_UserId",
                table: "EventSubscriptions",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BookingRequests_Users_UserId",
                table: "BookingRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_EventSubscriptions_Users_UserId",
                table: "EventSubscriptions");

            migrationBuilder.DropTable(
                name: "CurrencyExchangeOffices");

            migrationBuilder.DropTable(
                name: "GroupTravelBookings");

            migrationBuilder.DropTable(
                name: "NewsletterSubscribers");

            migrationBuilder.DropTable(
                name: "RewardPointTransactions");

            migrationBuilder.DropTable(
                name: "GroupTravelOpportunities");

            migrationBuilder.DropTable(
                name: "Comments");

            migrationBuilder.DropIndex(
                name: "IX_EventSubscriptions_UserId",
                table: "EventSubscriptions");

            migrationBuilder.DropIndex(
                name: "IX_BookingRequests_UserId",
                table: "BookingRequests");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "EventSubscriptions");

            migrationBuilder.DropColumn(
                name: "StartingTripPrice",
                table: "Drivers");

            migrationBuilder.DropColumn(
                name: "TripPrice",
                table: "Drivers");

            migrationBuilder.DropColumn(
                name: "CancellationPolicy",
                table: "BookingRequests");

            migrationBuilder.DropColumn(
                name: "CancelledAt",
                table: "BookingRequests");

            migrationBuilder.DropColumn(
                name: "DepositAmount",
                table: "BookingRequests");

            migrationBuilder.DropColumn(
                name: "DepositStatus",
                table: "BookingRequests");

            migrationBuilder.DropColumn(
                name: "PaymentReference",
                table: "BookingRequests");

            migrationBuilder.DropColumn(
                name: "PlatformCommission",
                table: "BookingRequests");

            migrationBuilder.DropColumn(
                name: "RefundStatus",
                table: "BookingRequests");

            migrationBuilder.DropColumn(
                name: "TripPrice",
                table: "BookingRequests");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "BookingRequests");

            migrationBuilder.AlterColumn<decimal>(
                name: "Rating",
                table: "Drivers",
                type: "decimal(3,2)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(3,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Location",
                table: "Drivers",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(120)",
                oldMaxLength: 120,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Languages",
                table: "Drivers",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FullName",
                table: "Drivers",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(120)",
                oldMaxLength: 120,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Drivers",
                type: "datetime2(0)",
                precision: 0,
                nullable: false,
                defaultValueSql: "(sysutcdatetime())",
                oldClrType: typeof(DateTime),
                oldType: "datetime2(0)",
                oldPrecision: 0,
                oldNullable: true,
                oldDefaultValueSql: "(sysutcdatetime())");
        }
    }
}
