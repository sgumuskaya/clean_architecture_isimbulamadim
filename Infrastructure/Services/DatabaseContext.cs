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
            .MapEnum<PreferredLanguageEnum>()
            .MapEnum<NotificationType>()
            .MapEnum<EmailPriority>()
            .MapEnum<EmailSendStatus>()
            .MapEnum<LanguageEnum>()
            .MapEnum<CategoryTypeEnum>()
             .MapEnum<PostTypeEnum>()
              .MapEnum<VoteTypeEnum>()
               .MapEnum<GenderEnum>()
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
      
        public DbSet<County> county { get; set; }
        public DbSet<CountyTranslation> county_translation { get; set; }
        public DbSet<Category> category { get; set; }
        public DbSet<CategoryTranslation> category_translation { get; set; }
       
        public DbSet<Post> post { get; set; }
        public DbSet<PostTranslation> post_translation { get; set; }
        
        public DbSet<Contact> contact { get; set; }
        public DbSet<Name> name { get; set; }
        public DbSet<NameComment> name_comment { get; set; }
        public DbSet<NameVote> name_vote { get; set; }
        public DbSet<FamousPerson> famous_person { get; set; }
        public DbSet<Comment> comment { get; set; }
        public DbSet<Poll> poll { get; set; }
        public DbSet<PollOption> poll_option { get; set; }
        public DbSet<Vote> vote { get; set; }
        public DbSet<VoteSelection> vote_selection { get; set; }
        //public DbSet<Venue> venue { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.HasPostgresExtension("unaccent")
                .HasPostgresEnum<Role>()

                .HasPostgresEnum<PreferredLanguageEnum>()
                .HasPostgresEnum<NotificationType>()

                .HasPostgresEnum<EmailPriority>()
                .HasPostgresEnum<EmailSendStatus>()
                .HasPostgresEnum<LanguageEnum>()
                .HasPostgresEnum<CategoryTypeEnum>()
                .HasPostgresEnum<PostTypeEnum>()

                .HasPostgresEnum<StatusEnum>()
                 .HasPostgresEnum<VoteTypeEnum>()
                  .HasPostgresEnum<GenderEnum>()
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
