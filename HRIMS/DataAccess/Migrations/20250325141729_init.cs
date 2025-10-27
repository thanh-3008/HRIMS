using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SystemSettings",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SettingName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    SettingValue = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemSettings", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ProfilePicture = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContactNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Role = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Departments",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ManagerID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departments", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Departments_Users_ManagerID",
                        column: x => x.ManagerID,
                        principalTable: "Users",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "FeedBacks",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ParentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeedBacks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FeedBacks_FeedBacks_ParentId",
                        column: x => x.ParentId,
                        principalTable: "FeedBacks",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FeedBacks_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "JobPosts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Position = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Quanity = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Salary = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobPosts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JobPosts_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Notifications",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Priotity = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Notifications_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Employees",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DepartmentID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    JobTitle = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    EmploymentStatus = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Employees_Departments_DepartmentID",
                        column: x => x.DepartmentID,
                        principalTable: "Departments",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Employees_Users_UserID",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "JobApplications",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    JobPostId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LinkCv = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Review = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    AppliedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    InterviewAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobApplications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JobApplications_JobPosts_JobPostId",
                        column: x => x.JobPostId,
                        principalTable: "JobPosts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Attendances",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CheckIn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CheckOut = table.Column<DateTime>(type: "datetime2", nullable: true),
                    WorkHours = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    IsReported = table.Column<bool>(type: "bit", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Attendances", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Attendances_Employees_EmployeeID",
                        column: x => x.EmployeeID,
                        principalTable: "Employees",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Contracts",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ContractType = table.Column<int>(type: "int", nullable: false),
                    SalaryTerms = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Salary = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contracts", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Contracts_Employees_EmployeeID",
                        column: x => x.EmployeeID,
                        principalTable: "Employees",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LeaveRequests",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LeaveType = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LeaveRequests", x => x.ID);
                    table.ForeignKey(
                        name: "FK_LeaveRequests_Employees_EmployeeID",
                        column: x => x.EmployeeID,
                        principalTable: "Employees",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Payrolls",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BasicSalary = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Bonus = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Deductions = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    IsApproved = table.Column<bool>(type: "bit", nullable: false),
                    NetSalary = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaymentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserID = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payrolls", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Payrolls_Employees_EmployeeID",
                        column: x => x.EmployeeID,
                        principalTable: "Employees",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Payrolls_Users_UserID",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "Tasks",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AssignedTo = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DepartmentID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tasks", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Tasks_Departments_DepartmentID",
                        column: x => x.DepartmentID,
                        principalTable: "Departments",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Tasks_Employees_AssignedTo",
                        column: x => x.AssignedTo,
                        principalTable: "Employees",
                        principalColumn: "ID");
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "ID", "ContactNumber", "CreatedAt", "Email", "FullName", "IsDeleted", "PasswordHash", "ProfilePicture", "Role", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("10e1d57e-0041-49df-a3c5-85d2e300cb5e"), null, new DateTime(2025, 3, 25, 14, 17, 19, 738, DateTimeKind.Utc).AddTicks(2416), "hr@gmail.com", "HR Manager", false, "$2a$11$oz6DdI.d1H2Fe0CK8Md/KOsYlr2JyvW88b0gwypkkuttQk4PtTKvy", null, 3, new DateTime(2025, 3, 25, 14, 17, 19, 738, DateTimeKind.Utc).AddTicks(2420) },
                    { new Guid("3390eaa3-7253-4b46-8f1b-71faa5f6b0a2"), null, new DateTime(2025, 3, 25, 14, 17, 20, 511, DateTimeKind.Utc).AddTicks(2203), "it5@gmail.com", "IT Employee 5", false, "$2a$11$wSEWwUxND4cdQt3DrgdZxeNpW7ub5OZ0y7jmeAErO9y.6mrpFs7qm", null, 1, new DateTime(2025, 3, 25, 14, 17, 20, 511, DateTimeKind.Utc).AddTicks(2207) },
                    { new Guid("3f74bf3f-799c-447c-aa4a-0e28d62b3e6b"), null, new DateTime(2025, 3, 25, 14, 17, 19, 618, DateTimeKind.Utc).AddTicks(4906), "admin@gmail.com", "Admin User", false, "$2a$11$7DdQL1Is9ww1ApM/uN1HMudg7H3ivuBwu3n/9EmptK2OUBW.I.VXO", null, 0, new DateTime(2025, 3, 25, 14, 17, 19, 618, DateTimeKind.Utc).AddTicks(4914) },
                    { new Guid("5fdf5257-54ab-4345-9ff4-22c18592687e"), null, new DateTime(2025, 3, 25, 14, 17, 20, 391, DateTimeKind.Utc).AddTicks(1240), "it4@gmail.com", "IT Employee 4", false, "$2a$11$3cUKdU8syqOWMalprIZUsOwgOJw5ISi6f3fmmblyUNK.5CeUGSFEe", null, 1, new DateTime(2025, 3, 25, 14, 17, 20, 391, DateTimeKind.Utc).AddTicks(1244) },
                    { new Guid("807f1316-3a52-4a05-9eae-9c569caacaad"), null, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(2361), "it6@gmail.com", "IT Employee 6", false, "$2a$11$RlEy4/TbqmP/znx9yhS0ae2uO221p8eYslVsHdL75hkiqFzbqlO3u", null, 1, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(2365) },
                    { new Guid("af1cab12-5fb0-45fb-ab91-b97d9163a49c"), null, new DateTime(2025, 3, 25, 14, 17, 20, 119, DateTimeKind.Utc).AddTicks(1946), "it2@gmail.com", "IT Employee 2", false, "$2a$11$Zyfd3covR.u5MZFMzCspR.aPT9ivC.EhxOdlusZW4PnH0PEYViH9q", null, 1, new DateTime(2025, 3, 25, 14, 17, 20, 119, DateTimeKind.Utc).AddTicks(1950) },
                    { new Guid("c4ac5ee2-0ded-42a5-9a3d-b91d9f42e090"), null, new DateTime(2025, 3, 25, 14, 17, 20, 273, DateTimeKind.Utc).AddTicks(6119), "it3@gmail.com", "IT Employee 3", false, "$2a$11$.Yp0vl1iw08/leHYEDdpeuQcKccki4zFqQS4a2CRRNOQ.XzCQt4B6", null, 1, new DateTime(2025, 3, 25, 14, 17, 20, 273, DateTimeKind.Utc).AddTicks(6123) },
                    { new Guid("ea4b2dc2-1d3e-4498-ba3e-20c33ca8dd1c"), null, new DateTime(2025, 3, 25, 14, 17, 19, 855, DateTimeKind.Utc).AddTicks(5206), "it@gmail.com", "IT Manager", false, "$2a$11$MnzPkzABuuYG4c4Nc89cE.3jnnKhIQT9.z3i7rT3kbPMeJfvlP87.", null, 2, new DateTime(2025, 3, 25, 14, 17, 19, 855, DateTimeKind.Utc).AddTicks(5211) },
                    { new Guid("f37e2b49-3e3c-4fa2-9bec-9f2d8464cfa7"), null, new DateTime(2025, 3, 25, 14, 17, 19, 970, DateTimeKind.Utc).AddTicks(9555), "it1@gmail.com", "IT Employee 1", false, "$2a$11$Rm9Q4ZLtXadatADX3bFn8O8Ujw7DV8I07np.npqAiW9A5iiMudA36", null, 1, new DateTime(2025, 3, 25, 14, 17, 19, 970, DateTimeKind.Utc).AddTicks(9559) }
                });

            migrationBuilder.InsertData(
                table: "Departments",
                columns: new[] { "ID", "CreatedAt", "IsDeleted", "ManagerID", "Name", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("39daac1a-a7e5-42c1-be73-04664b02e647"), new DateTime(2025, 3, 25, 14, 17, 19, 855, DateTimeKind.Utc).AddTicks(5321), false, new Guid("ea4b2dc2-1d3e-4498-ba3e-20c33ca8dd1c"), "IT", new DateTime(2025, 3, 25, 14, 17, 19, 855, DateTimeKind.Utc).AddTicks(5321) },
                    { new Guid("4c55e859-0feb-4e3d-b94e-9b23d2509adf"), new DateTime(2025, 3, 25, 14, 17, 19, 855, DateTimeKind.Utc).AddTicks(5323), false, new Guid("3f74bf3f-799c-447c-aa4a-0e28d62b3e6b"), "Ban giám đốc", new DateTime(2025, 3, 25, 14, 17, 19, 855, DateTimeKind.Utc).AddTicks(5323) },
                    { new Guid("a7eefba8-d607-439e-bb59-f68f197380e3"), new DateTime(2025, 3, 25, 14, 17, 19, 855, DateTimeKind.Utc).AddTicks(5314), false, new Guid("10e1d57e-0041-49df-a3c5-85d2e300cb5e"), "Hành chính nhân sự", new DateTime(2025, 3, 25, 14, 17, 19, 855, DateTimeKind.Utc).AddTicks(5315) }
                });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "ID", "CreatedAt", "DepartmentID", "EmploymentStatus", "IsDeleted", "JobTitle", "UpdatedAt", "UserID" },
                values: new object[,]
                {
                    { new Guid("4ecc2663-24dc-4051-825f-96fec234aa81"), new DateTime(2025, 3, 25, 14, 17, 19, 970, DateTimeKind.Utc).AddTicks(9618), new Guid("39daac1a-a7e5-42c1-be73-04664b02e647"), 0, false, "IT Staff", new DateTime(2025, 3, 25, 14, 17, 19, 970, DateTimeKind.Utc).AddTicks(9619), new Guid("f37e2b49-3e3c-4fa2-9bec-9f2d8464cfa7") },
                    { new Guid("aa20bf13-f6c5-4e34-8930-ae13ea5fa40c"), new DateTime(2025, 3, 25, 14, 17, 19, 855, DateTimeKind.Utc).AddTicks(5816), new Guid("4c55e859-0feb-4e3d-b94e-9b23d2509adf"), 0, false, "President", new DateTime(2025, 3, 25, 14, 17, 19, 855, DateTimeKind.Utc).AddTicks(5816), new Guid("3f74bf3f-799c-447c-aa4a-0e28d62b3e6b") },
                    { new Guid("befda769-9f44-4e26-aa5e-1fba2cac7e94"), new DateTime(2025, 3, 25, 14, 17, 20, 511, DateTimeKind.Utc).AddTicks(2272), new Guid("39daac1a-a7e5-42c1-be73-04664b02e647"), 0, false, "IT Staff", new DateTime(2025, 3, 25, 14, 17, 20, 511, DateTimeKind.Utc).AddTicks(2272), new Guid("3390eaa3-7253-4b46-8f1b-71faa5f6b0a2") },
                    { new Guid("c25049e4-fe25-46f5-9211-26ff9d651d98"), new DateTime(2025, 3, 25, 14, 17, 20, 119, DateTimeKind.Utc).AddTicks(2054), new Guid("39daac1a-a7e5-42c1-be73-04664b02e647"), 0, false, "IT Staff", new DateTime(2025, 3, 25, 14, 17, 20, 119, DateTimeKind.Utc).AddTicks(2055), new Guid("af1cab12-5fb0-45fb-ab91-b97d9163a49c") },
                    { new Guid("e9ec224b-8cea-42f5-a495-4919b9302e1b"), new DateTime(2025, 3, 25, 14, 17, 19, 855, DateTimeKind.Utc).AddTicks(5813), new Guid("39daac1a-a7e5-42c1-be73-04664b02e647"), 0, false, "IT Manager", new DateTime(2025, 3, 25, 14, 17, 19, 855, DateTimeKind.Utc).AddTicks(5813), new Guid("ea4b2dc2-1d3e-4498-ba3e-20c33ca8dd1c") },
                    { new Guid("f1f007dd-91bd-4040-9a15-c8cae95d42bf"), new DateTime(2025, 3, 25, 14, 17, 20, 391, DateTimeKind.Utc).AddTicks(1355), new Guid("39daac1a-a7e5-42c1-be73-04664b02e647"), 0, false, "IT Staff", new DateTime(2025, 3, 25, 14, 17, 20, 391, DateTimeKind.Utc).AddTicks(1355), new Guid("5fdf5257-54ab-4345-9ff4-22c18592687e") },
                    { new Guid("f32ddc7a-91cc-48e9-b050-b0be1a9f204f"), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(2438), new Guid("39daac1a-a7e5-42c1-be73-04664b02e647"), 0, false, "IT Staff", new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(2438), new Guid("807f1316-3a52-4a05-9eae-9c569caacaad") },
                    { new Guid("f5e05ebc-910f-48ca-8670-e13f5ab394b8"), new DateTime(2025, 3, 25, 14, 17, 20, 273, DateTimeKind.Utc).AddTicks(6186), new Guid("39daac1a-a7e5-42c1-be73-04664b02e647"), 0, false, "IT Staff", new DateTime(2025, 3, 25, 14, 17, 20, 273, DateTimeKind.Utc).AddTicks(6188), new Guid("c4ac5ee2-0ded-42a5-9a3d-b91d9f42e090") },
                    { new Guid("fe728254-f776-4138-af79-ba2592de148f"), new DateTime(2025, 3, 25, 14, 17, 19, 855, DateTimeKind.Utc).AddTicks(5809), new Guid("a7eefba8-d607-439e-bb59-f68f197380e3"), 0, false, "HR Manager", new DateTime(2025, 3, 25, 14, 17, 19, 855, DateTimeKind.Utc).AddTicks(5809), new Guid("10e1d57e-0041-49df-a3c5-85d2e300cb5e") }
                });

            migrationBuilder.InsertData(
                table: "Attendances",
                columns: new[] { "ID", "CheckIn", "CheckOut", "CreatedAt", "EmployeeID", "IsDeleted", "IsReported", "Note", "UpdatedAt", "WorkHours" },
                values: new object[,]
                {
                    { new Guid("0d3c9d06-8715-4a31-a30e-2928d1151de3"), new DateTime(2025, 3, 25, 5, 17, 20, 640, DateTimeKind.Utc).AddTicks(3246), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3246), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3247), new Guid("e9ec224b-8cea-42f5-a495-4919b9302e1b"), false, false, null, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3247), 8m },
                    { new Guid("186bdb73-3bc2-4f00-9405-e8193d652b91"), new DateTime(2025, 3, 25, 5, 17, 20, 640, DateTimeKind.Utc).AddTicks(3189), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3196), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3203), new Guid("fe728254-f776-4138-af79-ba2592de148f"), false, false, null, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3204), 8m },
                    { new Guid("1f41d50d-5fe6-4e11-abca-7f408c4bb8c9"), new DateTime(2025, 3, 25, 5, 17, 20, 640, DateTimeKind.Utc).AddTicks(3465), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3466), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3466), new Guid("f32ddc7a-91cc-48e9-b050-b0be1a9f204f"), false, false, null, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3466), 8m },
                    { new Guid("2c49cb86-7f28-4381-82da-94ad871a6f75"), new DateTime(2025, 3, 25, 5, 17, 20, 640, DateTimeKind.Utc).AddTicks(3446), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3446), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3446), new Guid("befda769-9f44-4e26-aa5e-1fba2cac7e94"), false, false, null, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3447), 8m },
                    { new Guid("35976b7f-0057-4057-ab36-b65cd711fb92"), new DateTime(2025, 3, 25, 5, 17, 20, 640, DateTimeKind.Utc).AddTicks(3435), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3435), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3436), new Guid("f1f007dd-91bd-4040-9a15-c8cae95d42bf"), false, false, null, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3436), 8m },
                    { new Guid("83642cc8-e966-43ab-b3a5-9d8953f9f615"), new DateTime(2025, 3, 25, 5, 17, 20, 640, DateTimeKind.Utc).AddTicks(3382), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3383), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3383), new Guid("aa20bf13-f6c5-4e34-8930-ae13ea5fa40c"), false, false, null, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3383), 8m },
                    { new Guid("845349d8-4a59-4c0b-9270-9cc80a6327d2"), new DateTime(2025, 3, 25, 5, 17, 20, 640, DateTimeKind.Utc).AddTicks(3396), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3396), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3396), new Guid("4ecc2663-24dc-4051-825f-96fec234aa81"), false, false, null, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3397), 8m },
                    { new Guid("9a31b926-e6c6-416d-b233-eda54cb6ce89"), new DateTime(2025, 3, 25, 5, 17, 20, 640, DateTimeKind.Utc).AddTicks(3409), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3409), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3410), new Guid("c25049e4-fe25-46f5-9211-26ff9d651d98"), false, false, null, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3410), 8m },
                    { new Guid("9e229d27-542c-4b70-a5de-35a1df98c0c4"), new DateTime(2025, 3, 25, 5, 17, 20, 640, DateTimeKind.Utc).AddTicks(3422), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3422), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3423), new Guid("f5e05ebc-910f-48ca-8670-e13f5ab394b8"), false, false, null, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3423), 8m }
                });

            migrationBuilder.InsertData(
                table: "Contracts",
                columns: new[] { "ID", "ContractType", "CreatedAt", "EmployeeID", "EndDate", "IsDeleted", "Salary", "SalaryTerms", "StartDate", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("1b4f497e-397d-4be6-80f9-50f50a45de94"), 0, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3183), new Guid("fe728254-f776-4138-af79-ba2592de148f"), new DateTime(2026, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3181), false, 2500m, "Lương cố định", new DateTime(2024, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3167), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3184) },
                    { new Guid("676d841c-d487-4192-8f79-2c7062e3fca1"), 0, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3381), new Guid("aa20bf13-f6c5-4e34-8930-ae13ea5fa40c"), new DateTime(2026, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3380), false, 2500m, "Lương cố định", new DateTime(2024, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3380), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3381) },
                    { new Guid("6f7b673e-2373-47e9-b5b4-df9ce9bdd274"), 0, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3420), new Guid("f5e05ebc-910f-48ca-8670-e13f5ab394b8"), new DateTime(2026, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3420), false, 2500m, "Lương cố định", new DateTime(2024, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3419), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3421) },
                    { new Guid("b805a789-5733-432e-855f-e243b45b6488"), 0, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3433), new Guid("f1f007dd-91bd-4040-9a15-c8cae95d42bf"), new DateTime(2026, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3433), false, 2500m, "Lương cố định", new DateTime(2024, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3432), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3434) },
                    { new Guid("be9e6ab9-6fe0-4e47-823c-31109f71e8c3"), 0, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3244), new Guid("e9ec224b-8cea-42f5-a495-4919b9302e1b"), new DateTime(2026, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3243), false, 2500m, "Lương cố định", new DateTime(2024, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3243), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3244) },
                    { new Guid("c3a490da-0e60-45f6-b224-e23cdbc1874d"), 0, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3394), new Guid("4ecc2663-24dc-4051-825f-96fec234aa81"), new DateTime(2026, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3394), false, 2500m, "Lương cố định", new DateTime(2024, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3393), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3394) },
                    { new Guid("d3499ff2-414c-4eb9-bb22-ed96c7cd9f5b"), 0, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3463), new Guid("f32ddc7a-91cc-48e9-b050-b0be1a9f204f"), new DateTime(2026, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3463), false, 2500m, "Lương cố định", new DateTime(2024, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3462), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3463) },
                    { new Guid("ebe047e5-d22d-4cdb-b946-098530482703"), 0, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3444), new Guid("befda769-9f44-4e26-aa5e-1fba2cac7e94"), new DateTime(2026, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3444), false, 2500m, "Lương cố định", new DateTime(2024, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3443), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3445) },
                    { new Guid("f0461ce3-46b9-446b-8947-66cce7615b48"), 0, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3405), new Guid("c25049e4-fe25-46f5-9211-26ff9d651d98"), new DateTime(2026, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3405), false, 2500m, "Lương cố định", new DateTime(2024, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3405), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3406) }
                });

            migrationBuilder.InsertData(
                table: "LeaveRequests",
                columns: new[] { "ID", "CreatedAt", "EmployeeID", "EndDate", "IsDeleted", "LeaveType", "Reason", "StartDate", "Status", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("105b9106-1f71-495d-a410-3ca417c65386"), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3469), new Guid("f32ddc7a-91cc-48e9-b050-b0be1a9f204f"), new DateTime(2025, 3, 22, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3468), false, 1, "Nghỉ phép", new DateTime(2025, 3, 20, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3468), 0, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3469) },
                    { new Guid("23ba4c5b-2bbe-4936-a2ed-91e4308e5bac"), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3386), new Guid("aa20bf13-f6c5-4e34-8930-ae13ea5fa40c"), new DateTime(2025, 3, 22, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3385), false, 1, "Nghỉ phép", new DateTime(2025, 3, 20, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3385), 0, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3386) },
                    { new Guid("3da3593c-dc43-40df-af24-9aea1f3dc2ca"), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3213), new Guid("fe728254-f776-4138-af79-ba2592de148f"), new DateTime(2025, 3, 22, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3212), false, 1, "Nghỉ phép", new DateTime(2025, 3, 20, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3210), 0, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3213) },
                    { new Guid("401ebf49-06ff-437c-ab91-033518600022"), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3438), new Guid("f1f007dd-91bd-4040-9a15-c8cae95d42bf"), new DateTime(2025, 3, 22, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3437), false, 1, "Nghỉ phép", new DateTime(2025, 3, 20, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3437), 0, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3438) },
                    { new Guid("6cd9059e-ba49-4904-bed0-d4c235c1da9c"), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3425), new Guid("f5e05ebc-910f-48ca-8670-e13f5ab394b8"), new DateTime(2025, 3, 22, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3425), false, 1, "Nghỉ phép", new DateTime(2025, 3, 20, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3424), 0, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3425) },
                    { new Guid("7a41caa8-2db3-452d-bb97-0f9c9cd3692f"), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3457), new Guid("befda769-9f44-4e26-aa5e-1fba2cac7e94"), new DateTime(2025, 3, 22, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3456), false, 1, "Nghỉ phép", new DateTime(2025, 3, 20, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3449), 0, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3457) },
                    { new Guid("84272f60-a369-4dcb-85be-5f0b17c623c4"), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3366), new Guid("e9ec224b-8cea-42f5-a495-4919b9302e1b"), new DateTime(2025, 3, 22, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3366), false, 1, "Nghỉ phép", new DateTime(2025, 3, 20, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3365), 0, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3366) },
                    { new Guid("8567594a-d912-4014-9f81-17a4479c807d"), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3399), new Guid("4ecc2663-24dc-4051-825f-96fec234aa81"), new DateTime(2025, 3, 22, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3398), false, 1, "Nghỉ phép", new DateTime(2025, 3, 20, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3398), 0, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3399) },
                    { new Guid("d381e000-e4f0-4465-b2c2-babc582f4fd5"), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3413), new Guid("c25049e4-fe25-46f5-9211-26ff9d651d98"), new DateTime(2025, 3, 22, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3412), false, 1, "Nghỉ phép", new DateTime(2025, 3, 20, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3412), 0, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3413) }
                });

            migrationBuilder.InsertData(
                table: "Payrolls",
                columns: new[] { "ID", "BasicSalary", "Bonus", "CreatedAt", "Deductions", "EmployeeID", "IsApproved", "IsDeleted", "NetSalary", "PaymentDate", "UpdatedAt", "UserID" },
                values: new object[,]
                {
                    { new Guid("06161bac-76d1-4bdc-ba55-a0128f34523b"), 2500m, 200m, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3222), 50m, new Guid("fe728254-f776-4138-af79-ba2592de148f"), false, false, 2650m, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3221), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3222), null },
                    { new Guid("131bdc53-2f05-4359-aabc-232862c879eb"), 2500m, 200m, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3368), 50m, new Guid("e9ec224b-8cea-42f5-a495-4919b9302e1b"), false, false, 2650m, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3368), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3369), null },
                    { new Guid("58fe4d3d-58d3-4917-9755-36fe174b17b4"), 2500m, 200m, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3471), 50m, new Guid("f32ddc7a-91cc-48e9-b050-b0be1a9f204f"), false, false, 2650m, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3471), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3471), null },
                    { new Guid("72327c95-d556-435d-8b57-33615318d352"), 2500m, 200m, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3401), 50m, new Guid("4ecc2663-24dc-4051-825f-96fec234aa81"), false, false, 2650m, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3401), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3401), null },
                    { new Guid("7537b319-ede9-4076-b68e-a9b4daf8f71a"), 2500m, 200m, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3415), 50m, new Guid("c25049e4-fe25-46f5-9211-26ff9d651d98"), false, false, 2650m, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3415), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3416), null },
                    { new Guid("7a3a8cbd-42d2-4db3-9590-10de05dcfc69"), 2500m, 200m, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3389), 50m, new Guid("aa20bf13-f6c5-4e34-8930-ae13ea5fa40c"), false, false, 2650m, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3389), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3390), null },
                    { new Guid("9826b932-92bb-41df-b52c-b71714f148a0"), 2500m, 200m, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3427), 50m, new Guid("f5e05ebc-910f-48ca-8670-e13f5ab394b8"), false, false, 2650m, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3427), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3427), null },
                    { new Guid("b3a6107b-768c-4b5b-82c1-4f5b3a9e3928"), 2500m, 200m, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3440), 50m, new Guid("f1f007dd-91bd-4040-9a15-c8cae95d42bf"), false, false, 2650m, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3439), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3440), null },
                    { new Guid("c316ffc8-e018-4c10-881f-f5ed8265e161"), 2500m, 200m, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3459), 50m, new Guid("befda769-9f44-4e26-aa5e-1fba2cac7e94"), false, false, 2650m, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3458), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3459), null }
                });

            migrationBuilder.InsertData(
                table: "Tasks",
                columns: new[] { "ID", "AssignedTo", "CreatedAt", "DepartmentID", "Description", "EndDate", "IsDeleted", "StartDate", "Status", "Title", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("124c3564-9258-4cec-945c-ea03ef01cb16"), new Guid("befda769-9f44-4e26-aa5e-1fba2cac7e94"), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3461), new Guid("39daac1a-a7e5-42c1-be73-04664b02e647"), "Hoàn thành nhiệm vụ", new DateTime(2025, 3, 28, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3461), false, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3460), 1, "Công việc hàng ngày", new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3461) },
                    { new Guid("1a8728e8-7d44-48e2-8767-945ac2f76bdb"), new Guid("fe728254-f776-4138-af79-ba2592de148f"), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3230), new Guid("a7eefba8-d607-439e-bb59-f68f197380e3"), "Hoàn thành nhiệm vụ", new DateTime(2025, 3, 28, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3229), false, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3229), 1, "Công việc hàng ngày", new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3231) },
                    { new Guid("8d9e9400-4191-48d8-a18b-41ffb384fe86"), new Guid("aa20bf13-f6c5-4e34-8930-ae13ea5fa40c"), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3392), new Guid("4c55e859-0feb-4e3d-b94e-9b23d2509adf"), "Hoàn thành nhiệm vụ", new DateTime(2025, 3, 28, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3391), false, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3391), 1, "Công việc hàng ngày", new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3392) },
                    { new Guid("92bcdbd3-8751-4733-993b-3382c73f0bc1"), new Guid("f32ddc7a-91cc-48e9-b050-b0be1a9f204f"), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3474), new Guid("39daac1a-a7e5-42c1-be73-04664b02e647"), "Hoàn thành nhiệm vụ", new DateTime(2025, 3, 28, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3473), false, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3473), 1, "Công việc hàng ngày", new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3474) },
                    { new Guid("b21dc9c2-f619-4218-aaaf-c3c82485f2f6"), new Guid("4ecc2663-24dc-4051-825f-96fec234aa81"), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3403), new Guid("39daac1a-a7e5-42c1-be73-04664b02e647"), "Hoàn thành nhiệm vụ", new DateTime(2025, 3, 28, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3403), false, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3402), 1, "Công việc hàng ngày", new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3403) },
                    { new Guid("cde30e6f-af0c-4bbd-ae12-61273168487d"), new Guid("f5e05ebc-910f-48ca-8670-e13f5ab394b8"), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3431), new Guid("39daac1a-a7e5-42c1-be73-04664b02e647"), "Hoàn thành nhiệm vụ", new DateTime(2025, 3, 28, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3430), false, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3430), 1, "Công việc hàng ngày", new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3431) },
                    { new Guid("df8cc46a-2143-4f83-bb65-58f48153c889"), new Guid("e9ec224b-8cea-42f5-a495-4919b9302e1b"), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3371), new Guid("39daac1a-a7e5-42c1-be73-04664b02e647"), "Hoàn thành nhiệm vụ", new DateTime(2025, 3, 28, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3370), false, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3370), 1, "Công việc hàng ngày", new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3371) },
                    { new Guid("f162bb04-029c-446e-9bee-afa04d250290"), new Guid("f1f007dd-91bd-4040-9a15-c8cae95d42bf"), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3442), new Guid("39daac1a-a7e5-42c1-be73-04664b02e647"), "Hoàn thành nhiệm vụ", new DateTime(2025, 3, 28, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3442), false, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3441), 1, "Công việc hàng ngày", new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3442) },
                    { new Guid("f2d92f9e-c7ef-4d98-aec8-dfb747385fda"), new Guid("c25049e4-fe25-46f5-9211-26ff9d651d98"), new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3418), new Guid("39daac1a-a7e5-42c1-be73-04664b02e647"), "Hoàn thành nhiệm vụ", new DateTime(2025, 3, 28, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3417), false, new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3417), 1, "Công việc hàng ngày", new DateTime(2025, 3, 25, 14, 17, 20, 640, DateTimeKind.Utc).AddTicks(3418) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Attendances_EmployeeID",
                table: "Attendances",
                column: "EmployeeID");

            migrationBuilder.CreateIndex(
                name: "IX_Contracts_EmployeeID",
                table: "Contracts",
                column: "EmployeeID");

            migrationBuilder.CreateIndex(
                name: "IX_Departments_ManagerID",
                table: "Departments",
                column: "ManagerID");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_DepartmentID",
                table: "Employees",
                column: "DepartmentID");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_UserID",
                table: "Employees",
                column: "UserID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FeedBacks_CreatedById",
                table: "FeedBacks",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_FeedBacks_ParentId",
                table: "FeedBacks",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_JobApplications_JobPostId",
                table: "JobApplications",
                column: "JobPostId");

            migrationBuilder.CreateIndex(
                name: "IX_JobPosts_CreatedById",
                table: "JobPosts",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_LeaveRequests_EmployeeID",
                table: "LeaveRequests",
                column: "EmployeeID");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_CreatedById",
                table: "Notifications",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Payrolls_EmployeeID",
                table: "Payrolls",
                column: "EmployeeID");

            migrationBuilder.CreateIndex(
                name: "IX_Payrolls_UserID",
                table: "Payrolls",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_AssignedTo",
                table: "Tasks",
                column: "AssignedTo");

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_DepartmentID",
                table: "Tasks",
                column: "DepartmentID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Attendances");

            migrationBuilder.DropTable(
                name: "Contracts");

            migrationBuilder.DropTable(
                name: "FeedBacks");

            migrationBuilder.DropTable(
                name: "JobApplications");

            migrationBuilder.DropTable(
                name: "LeaveRequests");

            migrationBuilder.DropTable(
                name: "Notifications");

            migrationBuilder.DropTable(
                name: "Payrolls");

            migrationBuilder.DropTable(
                name: "SystemSettings");

            migrationBuilder.DropTable(
                name: "Tasks");

            migrationBuilder.DropTable(
                name: "JobPosts");

            migrationBuilder.DropTable(
                name: "Employees");

            migrationBuilder.DropTable(
                name: "Departments");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
