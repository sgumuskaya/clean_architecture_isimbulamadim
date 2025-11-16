using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UserUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:Enum:book_type_enum", "template,user_book")
                .Annotation("Npgsql:Enum:book_version_type_enum", "gallery_version,standard_version")
                .Annotation("Npgsql:Enum:category_type_enum", "event,venue")
                .Annotation("Npgsql:Enum:company_state_enum", "unverified,pending_admin_verification,admin_approved,admin_rejected,active,suspended")
                .Annotation("Npgsql:Enum:email_priority", "low,normal,high")
                .Annotation("Npgsql:Enum:email_send_status", "pending,sent,error")
                .Annotation("Npgsql:Enum:language_enum", "tr,en")
                .Annotation("Npgsql:Enum:notification_type", "none")
                .Annotation("Npgsql:Enum:post_type_enum", "post,banner,slider")
                .Annotation("Npgsql:Enum:preferred_language_enum", "tr,en")
                .Annotation("Npgsql:Enum:professional_title_enum", "not_applicable,teaching_assistant,lecturer,associated_professor,professor")
                .Annotation("Npgsql:Enum:role", "admin,user,teacher,student,personal,school_principal")
                .Annotation("Npgsql:Enum:school_type_enum", "private_school,public_school")
                .Annotation("Npgsql:Enum:status_enum", "active,draft,waiting_approval,deleted")
                .Annotation("Npgsql:PostgresExtension:unaccent", ",,")
                .OldAnnotation("Npgsql:Enum:book_type_enum", "template,user_book")
                .OldAnnotation("Npgsql:Enum:book_version_type_enum", "gallery_version,standard_version")
                .OldAnnotation("Npgsql:Enum:category_type_enum", "event,venue")
                .OldAnnotation("Npgsql:Enum:company_state_enum", "unverified,pending_admin_verification,admin_approved,admin_rejected,active,suspended")
                .OldAnnotation("Npgsql:Enum:email_priority", "low,normal,high")
                .OldAnnotation("Npgsql:Enum:email_send_status", "pending,sent,error")
                .OldAnnotation("Npgsql:Enum:language_enum", "tr,en")
                .OldAnnotation("Npgsql:Enum:notification_type", "none")
                .OldAnnotation("Npgsql:Enum:post_type_enum", "post,banner,slider")
                .OldAnnotation("Npgsql:Enum:preferred_language_enum", "tr,en")
                .OldAnnotation("Npgsql:Enum:professional_title_enum", "not_applicable,teaching_assistant,lecturer,associated_professor,professor")
                .OldAnnotation("Npgsql:Enum:role", "admin,user,teacher,student,school_principal")
                .OldAnnotation("Npgsql:Enum:school_type_enum", "private_school,public_school")
                .OldAnnotation("Npgsql:Enum:status_enum", "active,draft,waiting_approval,deleted")
                .OldAnnotation("Npgsql:PostgresExtension:unaccent", ",,");

            migrationBuilder.AddColumn<bool>(
                name: "EmailUpdatePermission",
                table: "user",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EmailUpdatePermission",
                table: "user");

            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:Enum:book_type_enum", "template,user_book")
                .Annotation("Npgsql:Enum:book_version_type_enum", "gallery_version,standard_version")
                .Annotation("Npgsql:Enum:category_type_enum", "event,venue")
                .Annotation("Npgsql:Enum:company_state_enum", "unverified,pending_admin_verification,admin_approved,admin_rejected,active,suspended")
                .Annotation("Npgsql:Enum:email_priority", "low,normal,high")
                .Annotation("Npgsql:Enum:email_send_status", "pending,sent,error")
                .Annotation("Npgsql:Enum:language_enum", "tr,en")
                .Annotation("Npgsql:Enum:notification_type", "none")
                .Annotation("Npgsql:Enum:post_type_enum", "post,banner,slider")
                .Annotation("Npgsql:Enum:preferred_language_enum", "tr,en")
                .Annotation("Npgsql:Enum:professional_title_enum", "not_applicable,teaching_assistant,lecturer,associated_professor,professor")
                .Annotation("Npgsql:Enum:role", "admin,user,teacher,student,school_principal")
                .Annotation("Npgsql:Enum:school_type_enum", "private_school,public_school")
                .Annotation("Npgsql:Enum:status_enum", "active,draft,waiting_approval,deleted")
                .Annotation("Npgsql:PostgresExtension:unaccent", ",,")
                .OldAnnotation("Npgsql:Enum:book_type_enum", "template,user_book")
                .OldAnnotation("Npgsql:Enum:book_version_type_enum", "gallery_version,standard_version")
                .OldAnnotation("Npgsql:Enum:category_type_enum", "event,venue")
                .OldAnnotation("Npgsql:Enum:company_state_enum", "unverified,pending_admin_verification,admin_approved,admin_rejected,active,suspended")
                .OldAnnotation("Npgsql:Enum:email_priority", "low,normal,high")
                .OldAnnotation("Npgsql:Enum:email_send_status", "pending,sent,error")
                .OldAnnotation("Npgsql:Enum:language_enum", "tr,en")
                .OldAnnotation("Npgsql:Enum:notification_type", "none")
                .OldAnnotation("Npgsql:Enum:post_type_enum", "post,banner,slider")
                .OldAnnotation("Npgsql:Enum:preferred_language_enum", "tr,en")
                .OldAnnotation("Npgsql:Enum:professional_title_enum", "not_applicable,teaching_assistant,lecturer,associated_professor,professor")
                .OldAnnotation("Npgsql:Enum:role", "admin,user,teacher,student,personal,school_principal")
                .OldAnnotation("Npgsql:Enum:school_type_enum", "private_school,public_school")
                .OldAnnotation("Npgsql:Enum:status_enum", "active,draft,waiting_approval,deleted")
                .OldAnnotation("Npgsql:PostgresExtension:unaccent", ",,");
        }
    }
}
