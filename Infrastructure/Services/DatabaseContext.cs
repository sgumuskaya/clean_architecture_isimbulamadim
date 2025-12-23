using Ardalis.EFCore.Extensions;
using Core.BaseEntities;
using Core.Entities;
using Core.Enums.Newsletter;
using Core.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Infrastructure.Services
{
    public sealed class DatabaseContext : DbContext
    {
        private readonly IMediator Mediator;
        public DatabaseContext(DbContextOptions<DatabaseContext> options, IMediator mediator, bool migrate = true)
        : base(options)
        {
            Mediator = mediator;

            NpgsqlConnection.GlobalTypeMapper
            .MapEnum<Role>()
            .MapEnum<CompanyStateEnum>()
            .MapEnum<PreferredLanguageEnum>()
            .MapEnum<NotificationType>()
            .MapEnum<ProfessionalTitleEnum>()
            .MapEnum<EmailPriority>()
            .MapEnum<EmailSendStatus>()
            .MapEnum<LanguageEnum>()
            .MapEnum<CategoryTypeEnum>()
             .MapEnum<PostTypeEnum>()
            //.MapEnum<StatementType>()
            //.MapEnum<DSEPLearningModuleLevel>()
            // .MapEnum<DSEPLearningModuleTargetAudiance>()
            ;

            if (migrate)
            {
                Database.Migrate();
            }
        }
        public DbSet<User> user { get; set; }
        public DbSet<Event> events { get; set; }
        public DbSet<EventTranslation> event_translation { get; set; }
        public DbSet<Venue> venue { get; set; }
        public DbSet<VenueTranslation> venue_translation { get; set; }
        public DbSet<County> county { get; set; }
        public DbSet<CountyTranslation> county_translation { get; set; }
        public DbSet<Category> category { get; set; }
        public DbSet<CategoryTranslation> category_translation { get; set; }
        public DbSet<Artist> artist { get; set; }
        public DbSet<ArtistTranslation> artist_translation { get; set; }
        public DbSet<Sponsor> sponsor { get; set; }
        public DbSet<SponsorTranslation> sponsor_translation { get; set; }
        public DbSet<EventSponsor> event_sponsor { get; set; }
        public DbSet<Post> post { get; set; }
        public DbSet<PostTranslation> post_translation { get; set; }
        public DbSet<Book> book { get; set; }
        public DbSet<BookPage> book_page { get; set; }
        public DbSet<Asset> asset { get; set; }
        public DbSet<BookAsset> book_asset { get; set; }
        public DbSet<ClassRoom> classroom { get; set; }
        public DbSet<UserClassRoom> user_classroom { get; set; }
        public DbSet<School> school { get; set; }
        public DbSet<Contact> contact { get; set; }
        //public DbSet<Venue> venue { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.HasPostgresExtension("unaccent")
                .HasPostgresEnum<Role>()
                .HasPostgresEnum<CompanyStateEnum>()
                .HasPostgresEnum<PreferredLanguageEnum>()
                .HasPostgresEnum<NotificationType>()
                .HasPostgresEnum<ProfessionalTitleEnum>()
                .HasPostgresEnum<EmailPriority>()
                .HasPostgresEnum<EmailSendStatus>()
                .HasPostgresEnum<LanguageEnum>()
                .HasPostgresEnum<CategoryTypeEnum>()
                .HasPostgresEnum<PostTypeEnum>()
                .HasPostgresEnum<BookTypeEnum>()
                .HasPostgresEnum<BookVersionTypeEnum>()
                .HasPostgresEnum<SchoolTypeEnum>()
                .HasPostgresEnum<StatusEnum>()
                //.HasPostgresEnum<StatementType>()
                //.HasPostgresEnum<DSEPLearningModuleLevel>()
                //.HasPostgresEnum<DSEPLearningModuleTargetAudiance>()
                .ApplyAllConfigurationsFromCurrentAssembly();

            // For in-memory database testing, arrays are not supported otherwise
            if (!Database.IsNpgsql())
            {
                modelBuilder.Entity<User>(e =>
                {
                    e.Property(u => u.Roles)
                        .HasConversion(v => string.Join(";", v.Select(x => x.ToString())),
                            v => v.Split(';', StringSplitOptions.RemoveEmptyEntries).Select(x => (Role)Enum.Parse(typeof(Role), x, true)).ToList());
                });
                modelBuilder.Entity<Company>(e =>
                {
                    e.Property(i => i.AreasOfInterest)
                        .HasConversion(v => string.Join(";", v),
                            v => v.Split(';', StringSplitOptions.RemoveEmptyEntries).ToList());
                });
                //modelBuilder.Entity<DSEPLearningModule>(e =>
                //{
                //    e.Property(u => u.Levels)
                //        .HasConversion(v => string.Join(";", v.Select(x => x.ToString())),
                //            v => v.Split(';', StringSplitOptions.RemoveEmptyEntries).Select(x => (DSEPLearningModuleLevel)Enum.Parse(typeof(DSEPLearningModuleLevel), x, true)).ToList());
                //});



                //modelBuilder.Entity<Event>(e =>
                //{

                //});
                //modelBuilder.Entity<Venue>(e =>
                //{

                //});
                //modelBuilder.Entity<AddDSEPKeywordDTO>(e =>
                //{

                //});
                //modelBuilder.Entity<DSEPStakeholderRole>(e =>
                //{

                //});
                //modelBuilder.Entity<AddDSEPRoleDTO>(e =>
                //{

                //});

            }
        }
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSnakeCaseNamingConvention()
        //        .UseExceptionProcessor();
        //}

        //public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = new CancellationToken())
        //{
        //    int result = await base.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        //    // ignore events if no dispatcher provided
        //    if (Mediator == null) return result;

        //    // dispatch events only if save was successful
        //    var entitiesWithEvents = ChangeTracker.Entries<BaseEntity>()
        //        .Select(e => e.Entity)
        //        .Where(e => e.Events.Any())
        //        .ToArray();

        //    foreach (var entity in entitiesWithEvents)
        //    {
        //        var events = entity.Events.ToArray();
        //        entity.Events.Clear();
        //        foreach (var domainEvent in events)
        //        {
        //            await Mediator.Publish(domainEvent, cancellationToken).ConfigureAwait(false);
        //        }
        //    }

        //    return result;
        //}
        public override int SaveChanges()
        {
            return SaveChangesAsync().GetAwaiter().GetResult();
        }
    }
}
