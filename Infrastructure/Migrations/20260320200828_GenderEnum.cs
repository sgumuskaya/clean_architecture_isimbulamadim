using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class GenderEnum : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:Enum:category_type_enum", "event,venue,asset")
                .Annotation("Npgsql:Enum:email_priority", "low,normal,high")
                .Annotation("Npgsql:Enum:email_send_status", "pending,sent,error")
                .Annotation("Npgsql:Enum:gender_enum", "male,female,unisex")
                .Annotation("Npgsql:Enum:language_enum", "tr,en")
                .Annotation("Npgsql:Enum:notification_type", "none")
                .Annotation("Npgsql:Enum:post_type_enum", "post,banner,slider")
                .Annotation("Npgsql:Enum:preferred_language_enum", "tr,en")
                .Annotation("Npgsql:Enum:role", "admin,user,teacher,student,personal,school_principal")
                .Annotation("Npgsql:Enum:status_enum", "active,draft,waiting_approval,deleted")
                .Annotation("Npgsql:Enum:vote_type_enum", "like,dislike")
                .Annotation("Npgsql:PostgresExtension:unaccent", ",,")
                .OldAnnotation("Npgsql:Enum:category_type_enum", "event,venue,asset")
                .OldAnnotation("Npgsql:Enum:email_priority", "low,normal,high")
                .OldAnnotation("Npgsql:Enum:email_send_status", "pending,sent,error")
                .OldAnnotation("Npgsql:Enum:gender_enum", "male,female")
                .OldAnnotation("Npgsql:Enum:language_enum", "tr,en")
                .OldAnnotation("Npgsql:Enum:notification_type", "none")
                .OldAnnotation("Npgsql:Enum:post_type_enum", "post,banner,slider")
                .OldAnnotation("Npgsql:Enum:preferred_language_enum", "tr,en")
                .OldAnnotation("Npgsql:Enum:role", "admin,user,teacher,student,personal,school_principal")
                .OldAnnotation("Npgsql:Enum:status_enum", "active,draft,waiting_approval,deleted")
                .OldAnnotation("Npgsql:Enum:vote_type_enum", "like,dislike")
                .OldAnnotation("Npgsql:PostgresExtension:unaccent", ",,");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
                .Annotation("Npgsql:PostgresExtension:unaccent", ",,")
                .OldAnnotation("Npgsql:Enum:category_type_enum", "event,venue,asset")
                .OldAnnotation("Npgsql:Enum:email_priority", "low,normal,high")
                .OldAnnotation("Npgsql:Enum:email_send_status", "pending,sent,error")
                .OldAnnotation("Npgsql:Enum:gender_enum", "male,female,unisex")
                .OldAnnotation("Npgsql:Enum:language_enum", "tr,en")
                .OldAnnotation("Npgsql:Enum:notification_type", "none")
                .OldAnnotation("Npgsql:Enum:post_type_enum", "post,banner,slider")
                .OldAnnotation("Npgsql:Enum:preferred_language_enum", "tr,en")
                .OldAnnotation("Npgsql:Enum:role", "admin,user,teacher,student,personal,school_principal")
                .OldAnnotation("Npgsql:Enum:status_enum", "active,draft,waiting_approval,deleted")
                .OldAnnotation("Npgsql:Enum:vote_type_enum", "like,dislike")
                .OldAnnotation("Npgsql:PostgresExtension:unaccent", ",,");
        }
    }
}
