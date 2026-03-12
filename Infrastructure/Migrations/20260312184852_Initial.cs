using System;
using System.Collections.Generic;
using Core.Entities;
using Core.Enums;
using Core.Enums.Newsletter;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:Enum:category_type_enum", "event,venue,asset")
                .Annotation("Npgsql:Enum:email_priority", "low,normal,high")
                .Annotation("Npgsql:Enum:email_send_status", "pending,sent,error")
                .Annotation("Npgsql:Enum:gender_enum", "male,female")
                .Annotation("Npgsql:Enum:language_enum", "tr,en")
                .Annotation("Npgsql:Enum:notification_type", "none")
                .Annotation("Npgsql:Enum:post_type_enum", "post,banner,slider")
                .Annotation("Npgsql:Enum:preferred_language_enum", "tr,en")
                .Annotation("Npgsql:Enum:role", "admin,user,teacher,student,personal,school_principal")
                .Annotation("Npgsql:Enum:status_enum", "active,draft,waiting_approval,deleted")
                .Annotation("Npgsql:Enum:vote_type_enum", "like,dislike")
                .Annotation("Npgsql:PostgresExtension:unaccent", ",,");

            migrationBuilder.CreateTable(
                name: "category",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CategoryType = table.Column<CategoryTypeEnum>(type: "category_type_enum", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    CategoryParentId = table.Column<Guid>(type: "uuid", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    Deleted = table.Column<bool>(type: "boolean", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_category", x => x.Id);
                    table.ForeignKey(
                        name: "FK_category_category_CategoryParentId",
                        column: x => x.CategoryParentId,
                        principalTable: "category",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "county",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CountyType = table.Column<int>(type: "integer", nullable: false),
                    CountyParentId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    Deleted = table.Column<bool>(type: "boolean", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_county", x => x.Id);
                    table.ForeignKey(
                        name: "FK_county_county_CountyParentId",
                        column: x => x.CountyParentId,
                        principalTable: "county",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "name",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    NameTitle = table.Column<string>(type: "text", nullable: false),
                    NameDesc = table.Column<string>(type: "text", nullable: false),
                    ShortDesc = table.Column<string>(type: "text", nullable: false),
                    LikeCount = table.Column<int>(type: "integer", nullable: false),
                    DislikeCount = table.Column<int>(type: "integer", nullable: false),
                    CommentCount = table.Column<int>(type: "integer", nullable: false),
                    FavoriteCount = table.Column<int>(type: "integer", nullable: false),
                    Url = table.Column<string>(type: "text", nullable: false),
                    Genders = table.Column<List<GenderEnum>>(type: "gender_enum[]", nullable: false),
                    Origins = table.Column<int[]>(type: "integer[]", nullable: false),
                    Keywords = table.Column<List<string>>(type: "text[]", nullable: false),
                    ViewCount = table.Column<int>(type: "integer", nullable: false),
                    UniqueViewCount = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_name", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "post",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PostType = table.Column<PostTypeEnum>(type: "post_type_enum", nullable: false),
                    Image = table.Column<string>(type: "text", nullable: false),
                    uniqueHit = table.Column<int>(type: "integer", nullable: false),
                    viewHit = table.Column<int>(type: "integer", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    Deleted = table.Column<bool>(type: "boolean", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_post", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "category_translation",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CategoryName = table.Column<string>(type: "text", nullable: false),
                    LanguageCode = table.Column<LanguageEnum>(type: "language_enum", nullable: false),
                    CategoryId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    Deleted = table.Column<bool>(type: "boolean", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_category_translation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_category_translation_category_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "category",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "contact",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Email = table.Column<string>(type: "text", nullable: false),
                    Subject = table.Column<string>(type: "text", nullable: false),
                    Message = table.Column<string>(type: "text", nullable: false),
                    CountyId = table.Column<Guid>(type: "uuid", nullable: true),
                    ContactType = table.Column<int>(type: "integer", nullable: false),
                    AgeRange = table.Column<string>(type: "text", nullable: false),
                    EditorNote = table.Column<string>(type: "text", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    ContactStatus = table.Column<int>(type: "integer", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    IpAddress = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_contact", x => x.Id);
                    table.ForeignKey(
                        name: "FK_contact_county_CountyId",
                        column: x => x.CountyId,
                        principalTable: "county",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "county_translation",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CountyName = table.Column<string>(type: "text", nullable: false),
                    LanguageCode = table.Column<LanguageEnum>(type: "language_enum", nullable: false),
                    CountyId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    Deleted = table.Column<bool>(type: "boolean", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_county_translation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_county_translation_county_CountyId",
                        column: x => x.CountyId,
                        principalTable: "county",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "user",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Email = table.Column<string>(type: "text", nullable: false),
                    Password = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Surname = table.Column<string>(type: "text", nullable: true),
                    Avatar = table.Column<string>(type: "text", nullable: true),
                    isEmailVerified = table.Column<bool>(type: "boolean", nullable: false),
                    emailVerifyCode = table.Column<string>(type: "text", nullable: false),
                    emailVerifySendDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    emailVerifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    forgotPasswordEmailVerifyCode = table.Column<string>(type: "text", nullable: false),
                    forgotPasswordEmailSendDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    forgotPasswordChangeDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    passwordChangeDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsExternal = table.Column<bool>(type: "boolean", nullable: false),
                    SendNotifications = table.Column<bool>(type: "boolean", nullable: false),
                    RequirePasswordChange = table.Column<bool>(type: "boolean", nullable: false),
                    Roles = table.Column<List<Role>>(type: "role[]", nullable: false),
                    Language = table.Column<LanguageEnum>(type: "language_enum", nullable: false),
                    CountyId = table.Column<Guid>(type: "uuid", nullable: true),
                    EmailUpdatePermission = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user", x => x.Id);
                    table.ForeignKey(
                        name: "FK_user_county_CountyId",
                        column: x => x.CountyId,
                        principalTable: "county",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "famous_person",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PersonName = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    Image = table.Column<string>(type: "text", nullable: false),
                    NameId = table.Column<Guid>(type: "uuid", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_famous_person", x => x.Id);
                    table.ForeignKey(
                        name: "FK_famous_person_name_NameId",
                        column: x => x.NameId,
                        principalTable: "name",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "name_comment",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    NameId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    VisitorName = table.Column<string>(type: "text", nullable: false),
                    VisitorEmail = table.Column<string>(type: "text", nullable: false),
                    CommentText = table.Column<string>(type: "text", nullable: false),
                    IpAddress = table.Column<string>(type: "text", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_name_comment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_name_comment_name_NameId",
                        column: x => x.NameId,
                        principalTable: "name",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "name_vote",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    NameId = table.Column<Guid>(type: "uuid", nullable: false),
                    VoteType = table.Column<VoteTypeEnum>(type: "vote_type_enum", nullable: false),
                    IpAddress = table.Column<string>(type: "text", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: true),
                    VisitorKey = table.Column<string>(type: "text", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_name_vote", x => x.Id);
                    table.ForeignKey(
                        name: "FK_name_vote_name_NameId",
                        column: x => x.NameId,
                        principalTable: "name",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "post_translation",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    LanguageCode = table.Column<LanguageEnum>(type: "language_enum", nullable: false),
                    PostTitle = table.Column<string>(type: "text", nullable: false),
                    PostSummary = table.Column<string>(type: "text", nullable: false),
                    PostContent = table.Column<string>(type: "text", nullable: false),
                    Url = table.Column<string>(type: "text", nullable: false),
                    Ordering = table.Column<int>(type: "integer", nullable: false),
                    PostId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    Deleted = table.Column<bool>(type: "boolean", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_post_translation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_post_translation_post_PostId",
                        column: x => x.PostId,
                        principalTable: "post",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "comment",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CommentTitle = table.Column<string>(type: "text", nullable: false),
                    Content = table.Column<string>(type: "text", nullable: false),
                    AuthorName = table.Column<string>(type: "text", nullable: false),
                    AuthorEmail = table.Column<string>(type: "text", nullable: false),
                    AuthorPhone = table.Column<string>(type: "text", nullable: false),
                    NameId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_comment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_comment_name_NameId",
                        column: x => x.NameId,
                        principalTable: "name",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_comment_user_UserId",
                        column: x => x.UserId,
                        principalTable: "user",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "NewsletterEmail",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PublisherId = table.Column<Guid>(type: "uuid", nullable: false),
                    Subject = table.Column<string>(type: "text", nullable: false),
                    Body = table.Column<string>(type: "text", nullable: false),
                    NewsletterChannel = table.Column<string>(type: "text", nullable: false),
                    Priority = table.Column<EmailPriority>(type: "email_priority", nullable: false),
                    InitialRecipientsCount = table.Column<int>(type: "integer", nullable: false),
                    ExpeditionEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NewsletterEmail", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NewsletterEmail_user_PublisherId",
                        column: x => x.PublisherId,
                        principalTable: "user",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PasswordAction",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    IsComplete = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PasswordAction", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PasswordAction_user_UserId",
                        column: x => x.UserId,
                        principalTable: "user",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "poll",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    QuestionTitle = table.Column<string>(type: "text", nullable: false),
                    QuestionContent = table.Column<string>(type: "text", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_poll", x => x.Id);
                    table.ForeignKey(
                        name: "FK_poll_user_UserId",
                        column: x => x.UserId,
                        principalTable: "user",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "PushNotificationSubscription",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Endpoint = table.Column<string>(type: "text", nullable: false),
                    ExpirationTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    P256dh = table.Column<string>(type: "text", nullable: false),
                    Auth = table.Column<string>(type: "text", nullable: false),
                    AcademicUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    CompanyUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PushNotificationSubscription", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PushNotificationSubscription_user_CompanyUserId",
                        column: x => x.CompanyUserId,
                        principalTable: "user",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "RefreshToken",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Email = table.Column<string>(type: "text", nullable: false),
                    Token = table.Column<string>(type: "text", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    ExpirationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefreshToken", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RefreshToken_user_UserId",
                        column: x => x.UserId,
                        principalTable: "user",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EmailRecipient",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    EmailId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserRecipientId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmailRecipient", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmailRecipient_NewsletterEmail_EmailId",
                        column: x => x.EmailId,
                        principalTable: "NewsletterEmail",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EmailRecipient_user_UserRecipientId",
                        column: x => x.UserRecipientId,
                        principalTable: "user",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "poll_option",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PollId = table.Column<Guid>(type: "uuid", nullable: false),
                    Text = table.Column<string>(type: "text", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: true),
                    NameId = table.Column<Guid>(type: "uuid", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_poll_option", x => x.Id);
                    table.ForeignKey(
                        name: "FK_poll_option_name_NameId",
                        column: x => x.NameId,
                        principalTable: "name",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_poll_option_poll_PollId",
                        column: x => x.PollId,
                        principalTable: "poll",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_poll_option_user_UserId",
                        column: x => x.UserId,
                        principalTable: "user",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "vote",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PollOptionId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: true),
                    IpAddress = table.Column<string>(type: "text", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_vote", x => x.Id);
                    table.ForeignKey(
                        name: "FK_vote_poll_option_PollOptionId",
                        column: x => x.PollOptionId,
                        principalTable: "poll_option",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_vote_user_UserId",
                        column: x => x.UserId,
                        principalTable: "user",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_category_CategoryParentId",
                table: "category",
                column: "CategoryParentId");

            migrationBuilder.CreateIndex(
                name: "IX_category_translation_CategoryId",
                table: "category_translation",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_comment_NameId",
                table: "comment",
                column: "NameId");

            migrationBuilder.CreateIndex(
                name: "IX_comment_UserId",
                table: "comment",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_contact_CountyId",
                table: "contact",
                column: "CountyId");

            migrationBuilder.CreateIndex(
                name: "IX_county_CountyParentId",
                table: "county",
                column: "CountyParentId");

            migrationBuilder.CreateIndex(
                name: "IX_county_translation_CountyId",
                table: "county_translation",
                column: "CountyId");

            migrationBuilder.CreateIndex(
                name: "IX_EmailRecipient_EmailId",
                table: "EmailRecipient",
                column: "EmailId");

            migrationBuilder.CreateIndex(
                name: "IX_EmailRecipient_UserRecipientId",
                table: "EmailRecipient",
                column: "UserRecipientId");

            migrationBuilder.CreateIndex(
                name: "IX_famous_person_NameId",
                table: "famous_person",
                column: "NameId");

            migrationBuilder.CreateIndex(
                name: "IX_name_comment_NameId",
                table: "name_comment",
                column: "NameId");

            migrationBuilder.CreateIndex(
                name: "IX_name_vote_NameId_UserId",
                table: "name_vote",
                columns: new[] { "NameId", "UserId" },
                unique: true,
                filter: "\"UserId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_name_vote_NameId_VisitorKey",
                table: "name_vote",
                columns: new[] { "NameId", "VisitorKey" },
                unique: true,
                filter: "\"VisitorKey\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_NewsletterEmail_PublisherId",
                table: "NewsletterEmail",
                column: "PublisherId");

            migrationBuilder.CreateIndex(
                name: "IX_PasswordAction_UserId",
                table: "PasswordAction",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_poll_UserId",
                table: "poll",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_poll_option_NameId",
                table: "poll_option",
                column: "NameId");

            migrationBuilder.CreateIndex(
                name: "IX_poll_option_PollId",
                table: "poll_option",
                column: "PollId");

            migrationBuilder.CreateIndex(
                name: "IX_poll_option_UserId",
                table: "poll_option",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_post_translation_PostId",
                table: "post_translation",
                column: "PostId");

            migrationBuilder.CreateIndex(
                name: "IX_PushNotificationSubscription_CompanyUserId",
                table: "PushNotificationSubscription",
                column: "CompanyUserId");

            migrationBuilder.CreateIndex(
                name: "IX_RefreshToken_UserId",
                table: "RefreshToken",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_user_CountyId",
                table: "user",
                column: "CountyId");

            migrationBuilder.CreateIndex(
                name: "IX_user_Email",
                table: "user",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_vote_PollOptionId",
                table: "vote",
                column: "PollOptionId");

            migrationBuilder.CreateIndex(
                name: "IX_vote_UserId",
                table: "vote",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "category_translation");

            migrationBuilder.DropTable(
                name: "comment");

            migrationBuilder.DropTable(
                name: "contact");

            migrationBuilder.DropTable(
                name: "county_translation");

            migrationBuilder.DropTable(
                name: "EmailRecipient");

            migrationBuilder.DropTable(
                name: "famous_person");

            migrationBuilder.DropTable(
                name: "name_comment");

            migrationBuilder.DropTable(
                name: "name_vote");

            migrationBuilder.DropTable(
                name: "PasswordAction");

            migrationBuilder.DropTable(
                name: "post_translation");

            migrationBuilder.DropTable(
                name: "PushNotificationSubscription");

            migrationBuilder.DropTable(
                name: "RefreshToken");

            migrationBuilder.DropTable(
                name: "vote");

            migrationBuilder.DropTable(
                name: "category");

            migrationBuilder.DropTable(
                name: "NewsletterEmail");

            migrationBuilder.DropTable(
                name: "post");

            migrationBuilder.DropTable(
                name: "poll_option");

            migrationBuilder.DropTable(
                name: "name");

            migrationBuilder.DropTable(
                name: "poll");

            migrationBuilder.DropTable(
                name: "user");

            migrationBuilder.DropTable(
                name: "county");
        }
    }
}
