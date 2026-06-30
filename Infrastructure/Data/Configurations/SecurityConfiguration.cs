using Core.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<UserEntity>
    {
        public void Configure(EntityTypeBuilder<UserEntity> builder)
        {
            builder.ToTable("Users");

            builder.Property(e => e.UserName).HasMaxLength(256);
            builder.Property(e => e.NormalizedUserName).HasMaxLength(256);
            builder.Property(e => e.Email).HasMaxLength(256);
            builder.Property(e => e.NormalizedEmail).HasMaxLength(256);

            builder.HasOne(e => e.People)
                .WithMany(e => e.Users)
                .HasForeignKey(e => e.PeopleId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class RoleConfiguration : IEntityTypeConfiguration<RoleEntity>
    {
        public void Configure(EntityTypeBuilder<RoleEntity> builder)
        {
            builder.ToTable("Roles");
            builder.Property(p => p.Name).IsRequired().HasMaxLength(50);
        }
    }

    public class SystemClaimConfiguration : IEntityTypeConfiguration<SystemClaimEntity>
    {
        public void Configure(EntityTypeBuilder<SystemClaimEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Name).IsRequired().HasMaxLength(50);
            builder.Property(e => e.Title).HasMaxLength(50);
            builder.Property(e => e.Description).HasMaxLength(200);
            builder.Property(e => e.Code).IsRequired();

            builder.HasIndex(e => e.Code).IsUnique();
            builder.HasIndex(e => e.Name).IsUnique();

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class RoleSystemClaimConfiguration : IEntityTypeConfiguration<RoleSystemClaimEntity>
    {
        public void Configure(EntityTypeBuilder<RoleSystemClaimEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.HasOne(e => e.Role)
                .WithMany()
                .HasForeignKey(e => e.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.SystemClaim)
                .WithMany(e => e.RoleSystemClaims)
                .HasForeignKey(e => e.SystemClaimId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(e => new { e.RoleId, e.SystemClaimId }).IsUnique();

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class UserAccessConfiguration : IEntityTypeConfiguration<UserAccessEntity>
    {
        public void Configure(EntityTypeBuilder<UserAccessEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.HasOne(e => e.User)
                .WithMany(e => e.UserAccesses)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Role)
                .WithMany(e => e.UserAccesses)
                .HasForeignKey(e => e.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.SystemClaim)
                .WithMany(e => e.UserAccesses)
                .HasForeignKey(e => e.SystemClaimId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasCheckConstraint("CK_UserAccess_RoleOrClaim",
                "([RoleId] IS NOT NULL AND [SystemClaimId] IS NULL) OR ([RoleId] IS NULL AND [SystemClaimId] IS NOT NULL)");

            builder.HasIndex(e => new { e.UserId, e.RoleId }).HasFilter("[RoleId] IS NOT NULL");
            builder.HasIndex(e => new { e.UserId, e.SystemClaimId }).HasFilter("[SystemClaimId] IS NOT NULL");

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class UserSystemClaimConfiguration : IEntityTypeConfiguration<UserSystemClaimEntity>
    {
        public void Configure(EntityTypeBuilder<UserSystemClaimEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.HasIndex(e => e.UserId);
            builder.HasIndex(e => e.SystemClaimId);
            builder.HasIndex(e => new { e.UserId, e.SystemClaimId }).IsUnique();

            builder.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.SystemClaim)
                .WithMany()
                .HasForeignKey(e => e.SystemClaimId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class UserLoginConfiguration : IEntityTypeConfiguration<IdentityUserLogin<int>>
    {
        public void Configure(EntityTypeBuilder<IdentityUserLogin<int>> builder)
        {
            builder.ToTable("UserLogins");
        }
    }

    public class UserTokenConfiguration : IEntityTypeConfiguration<IdentityUserToken<int>>
    {
        public void Configure(EntityTypeBuilder<IdentityUserToken<int>> builder)
        {
            builder.ToTable("UserTokens");
        }
    }

    public class OAuth2ClientConfiguration : IEntityTypeConfiguration<OAuth2ClientEntity>
    {
        public void Configure(EntityTypeBuilder<OAuth2ClientEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.HasIndex(e => e.ClientId).IsUnique();

            builder.Property(e => e.ClientId).IsRequired().HasMaxLength(100);
            builder.Property(e => e.Name).IsRequired().HasMaxLength(200);
            builder.Property(e => e.Description).HasMaxLength(500);
            builder.Property(e => e.ClientSecretHash).IsRequired().HasMaxLength(500);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class OAuth2AuthorizationCodeConfiguration : IEntityTypeConfiguration<OAuth2AuthorizationCodeEntity>
    {
        public void Configure(EntityTypeBuilder<OAuth2AuthorizationCodeEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.HasIndex(e => e.Code).IsUnique();

            builder.Property(e => e.Code).IsRequired().HasMaxLength(100);
            builder.Property(e => e.ClientId).IsRequired().HasMaxLength(100);
            builder.Property(e => e.RedirectUri).IsRequired().HasMaxLength(500);
            builder.Property(e => e.Scopes).HasMaxLength(500);
            builder.Property(e => e.CodeChallenge).HasMaxLength(200);
            builder.Property(e => e.CodeChallengeMethod).HasMaxLength(10);
        }
    }

    public class OAuth2RefreshTokenConfiguration : IEntityTypeConfiguration<OAuth2RefreshTokenEntity>
    {
        public void Configure(EntityTypeBuilder<OAuth2RefreshTokenEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.HasIndex(e => e.TokenHash).IsUnique();

            builder.Property(e => e.TokenHash).IsRequired().HasMaxLength(500);
            builder.Property(e => e.ClientId).IsRequired().HasMaxLength(100);
            builder.Property(e => e.Scopes).HasMaxLength(500);
            builder.Property(e => e.IpAddress).HasMaxLength(50);
            builder.Property(e => e.UserAgent).HasMaxLength(500);
            builder.Property(e => e.Platform).HasMaxLength(50);
            builder.Property(e => e.Browser).HasMaxLength(100);
            builder.Property(e => e.DeviceType).HasMaxLength(50);
        }
    }
}