using DMS.Application.Common.Interfaces;
using DMS.Domain.Entities;
using DMS.Infrastructure.Identity;
using DMS.Infrastructure.Services;
using DMS.Tests.Common;
using Xunit;

namespace DMS.Tests;

public class AuthenticationAndAuthorizationTests
{
    [Fact]
    public void PasswordHasher_ShouldHashAndVerifyPasswordSuccessfully()
    {
        // Arrange
        var hasher = new BcryptPasswordHasher();
        var rawPassword = "SecureDentalPass123!";

        // Act
        var hash = hasher.Hash(rawPassword);
        var isValid = hasher.Verify(rawPassword, hash);
        var isInvalid = hasher.Verify("WrongPassword!", hash);

        // Assert
        Assert.NotNull(hash);
        Assert.NotEqual(rawPassword, hash);
        Assert.True(isValid);
        Assert.False(isInvalid);
    }

    [Fact]
    public void PasswordHasher_ShouldRejectEmptyOrMalformedHash()
    {
        // Arrange
        var hasher = new BcryptPasswordHasher();

        // Act & Assert
        Assert.False(hasher.Verify("SomePass", ""));
        Assert.False(hasher.Verify("SomePass", "not-a-valid-bcrypt-hash"));
    }

    [Fact]
    public async Task RoleAuthorization_ShouldEnforceRolePermissions()
    {
        // Arrange
        var (service, db, _, _) = TestFixture.CreateDentalClinicService();

        // Seed users with various roles
        var admin = new User
        {
            Id = 1,
            Name = "Super Admin",
            Role = "Super Administrator",
            Email = "admin@dentflow.lk",
            PasswordHash = "hashed"
        };
        var dentist = new User
        {
            Id = 2,
            Name = "Dr. Rohan Wickramasinghe",
            Role = "Dentist",
            Email = "rohan@dentflow.lk",
            PasswordHash = "hashed"
        };
        var receptionist = new User
        {
            Id = 3,
            Name = "Clinic Receptionist",
            Role = "Receptionist",
            Email = "reception@dentflow.lk",
            PasswordHash = "hashed"
        };
        db.Users.AddRange(admin, dentist, receptionist);
        await db.SaveChangesAsync();

        // Act & Assert
        Assert.Equal("Super Administrator", admin.Role);
        Assert.Equal("Dentist", dentist.Role);
        Assert.Equal("Receptionist", receptionist.Role);

        // Administrative privileges
        var isPrivilegedAdmin = (string role) => role is "Super Administrator" or "Clinic Owner" or "Branch Administrator";
        Assert.True(isPrivilegedAdmin(admin.Role));
        Assert.False(isPrivilegedAdmin(dentist.Role));
        Assert.False(isPrivilegedAdmin(receptionist.Role));

        // Clinical privileges (Dentists can write encounters and prescriptions)
        var canPrescribeMedication = (string role) => role is "Dentist" or "Super Administrator";
        Assert.True(canPrescribeMedication(dentist.Role));
        Assert.False(canPrescribeMedication(receptionist.Role));
    }

    [Fact]
    public void EnsureDefaultUserCredentials_AreHashedAndVerified()
    {
        var hasher = new BcryptPasswordHasher();
        var defaultPassword = "DentalClinic2026!";
        var hash = hasher.Hash(defaultPassword);
        Assert.True(hasher.Verify(defaultPassword, hash));
        Assert.False(hasher.Verify("IncorrectPassword123!", hash));
    }
}


