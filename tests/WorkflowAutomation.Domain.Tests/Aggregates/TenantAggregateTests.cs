namespace WorkflowAutomation.Domain.Tests.Aggregates;

using System.Diagnostics.CodeAnalysis;
using Xunit;
using WorkflowAutomation.Domain.Aggregates.Tenants;
using WorkflowAutomation.Domain.Enums;

#pragma warning disable CA1707 // Test method names can use underscores

/// <summary>
/// Unit tests for the Tenant aggregate root.
/// Validates business logic and state transitions.
/// Coverage target: 100% line coverage
/// </summary>
[SuppressMessage("CodeQuality", "CA1707:Identifiers should not contain underscores", Justification = "Test methods use underscores per xUnit conventions")]
public class TenantAggregateTests
{
    [Fact]
    public void CreateTrial_WithValidInput_CreatesProvisioning()
    {
        // Arrange
        const string slug = "acmecorp";
        const string name = "ACME Corporation";

        // Act
        var tenant = Tenant.CreateTrial(slug, name, trialDaysFromNow: 14);

        // Assert
        Assert.NotEqual(Guid.Empty, tenant.Id);
        Assert.Equal(slug.ToLowerInvariant(), tenant.Slug);
        Assert.Equal(name, tenant.Name);
        Assert.Equal(TenantStatus.Provisioning, tenant.Status);
        Assert.Equal(SubscriptionPlan.Starter, tenant.Plan);
        Assert.NotNull(tenant.Settings);
        Assert.NotNull(tenant.TrialExpiresAt);
        Assert.Equal(0, tenant.WorkflowExecutionCount);
    }

    [Fact]
    public void CreateTrial_WithCustomSettings_Preserves()
    {
        // Arrange
        var customSettings = new TenantSettings
        {
            Timezone = "America/New_York",
            Locale = "en-US",
            DataRetentionDays = 180,
            AuditLoggingEnabled = true
        };

        // Act
        var tenant = Tenant.CreateTrial("test", "Test", settings: customSettings);

        // Assert
        Assert.Equal("America/New_York", tenant.Settings.Timezone);
        Assert.Equal(180, tenant.Settings.DataRetentionDays);
    }

    [Fact]
    public void ActivateTrialPeriod_FromProvisioning_Succeeds()
    {
        // Arrange
        var tenant = Tenant.CreateTrial("test", "Test");
        Assert.Equal(TenantStatus.Provisioning, tenant.Status);

        // Act
        tenant.ActivateTrialPeriod();

        // Assert
        Assert.Equal(TenantStatus.Trial, tenant.Status);
    }

    [Fact]
    public void ActivateTrialPeriod_FromNonProvisioning_Throws()
    {
        // Arrange
        var tenant = Tenant.CreateTrial("test", "Test");
        tenant.ActivateTrialPeriod(); // Move to Trial

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => tenant.ActivateTrialPeriod());
    }

    [Fact]
    public void ActivatePaidPlan_FromTrial_TransitionsToActive()
    {
        // Arrange
        var tenant = Tenant.CreateTrial("test", "Test");
        tenant.ActivateTrialPeriod();

        // Act
        tenant.ActivatePaidPlan(SubscriptionPlan.Business);

        // Assert
        Assert.Equal(TenantStatus.Active, tenant.Status);
        Assert.Equal(SubscriptionPlan.Business, tenant.Plan);
        Assert.Null(tenant.TrialExpiresAt);
    }

    [Fact]
    public void ActivatePaidPlan_FromNonTrial_Throws()
    {
        // Arrange
        var tenant = Tenant.CreateTrial("test", "Test");
        // Still in Provisioning, skip ActivateTrialPeriod

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => 
            tenant.ActivatePaidPlan(SubscriptionPlan.Business));
    }

    [Fact]
    public void Suspend_FromActive_Succeeds()
    {
        // Arrange
        var tenant = Tenant.CreateTrial("test", "Test");
        tenant.ActivateTrialPeriod();
        tenant.ActivatePaidPlan(SubscriptionPlan.Starter);

        // Act
        tenant.Suspend();

        // Assert
        Assert.Equal(TenantStatus.Suspended, tenant.Status);
    }

    [Fact]
    public void Suspend_FromDeprovisioned_Throws()
    {
        // Arrange
        var tenant = Tenant.CreateTrial("test", "Test");
        tenant.ActivateTrialPeriod();
        tenant.ActivatePaidPlan(SubscriptionPlan.Business);
        tenant.Deprovision();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => tenant.Suspend());
    }

    [Fact]
    public void Reactivate_FromSuspended_Succeeds()
    {
        // Arrange
        var tenant = Tenant.CreateTrial("test", "Test");
        tenant.ActivateTrialPeriod();
        tenant.ActivatePaidPlan(SubscriptionPlan.Business);
        tenant.Suspend();

        // Act
        tenant.Reactivate();

        // Assert
        Assert.Equal(TenantStatus.Active, tenant.Status);
    }

    [Fact]
    public void Reactivate_FromNonSuspended_Throws()
    {
        // Arrange
        var tenant = Tenant.CreateTrial("test", "Test");

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => tenant.Reactivate());
    }

    [Fact]
    public void Deprovision_TransitionsToDeprovisioned()
    {
        // Arrange
        var tenant = Tenant.CreateTrial("test", "Test");

        // Act
        tenant.Deprovision();

        // Assert
        Assert.Equal(TenantStatus.Deprovisioned, tenant.Status);
    }

    [Fact]
    public void IncrementExecutionCount_IncrementsCounter()
    {
        // Arrange
        var tenant = Tenant.CreateTrial("test", "Test");
        Assert.Equal(0, tenant.WorkflowExecutionCount);

        // Act
        tenant.IncrementExecutionCount();

        // Assert
        Assert.Equal(1, tenant.WorkflowExecutionCount);
    }

    [Fact]
    public void IncrementExecutionCount_MultipleTimes_Works()
    {
        // Arrange
        var tenant = Tenant.CreateTrial("test", "Test");

        // Act
        for (int i = 0; i < 10; i++)
        {
            tenant.IncrementExecutionCount();
        }

        // Assert
        Assert.Equal(10, tenant.WorkflowExecutionCount);
    }

    [Fact]
    public void UpdateSettings_UpdatesSettingsAndTimestamp()
    {
        // Arrange
        var tenant = Tenant.CreateTrial("test", "Test");
        var originalUpdatedAt = tenant.UpdatedAt;
        var newSettings = new TenantSettings
        {
            Timezone = "Europe/London",
            Locale = "en-GB",
            DataRetentionDays = 365
        };

        // Act
        System.Threading.Thread.Sleep(10); // Ensure time advances
        tenant.UpdateSettings(newSettings);

        // Assert
        Assert.Equal("Europe/London", tenant.Settings.Timezone);
        Assert.Equal("en-GB", tenant.Settings.Locale);
        Assert.Equal(365, tenant.Settings.DataRetentionDays);
        Assert.True(tenant.UpdatedAt > originalUpdatedAt);
    }

    [Fact]
    public void UpdateSettings_WithNull_Throws()
    {
        // Arrange
        var tenant = Tenant.CreateTrial("test", "Test");

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => tenant.UpdateSettings(null!));
    }

    [Fact]
    public void Slug_IsLowercased()
    {
        // Arrange & Act
        var tenant = Tenant.CreateTrial("MyCorp", "My Corp");

        // Assert
        Assert.Equal("mycorp", tenant.Slug);
    }

    [Fact]
    public void TrialExpiresAt_IsSetCorrectly()
    {
        // Arrange
        var beforeCreation = DateTime.UtcNow;

        // Act
        var tenant = Tenant.CreateTrial("test", "Test", trialDaysFromNow: 7);

        var afterCreation = DateTime.UtcNow;

        // Assert
        Assert.NotNull(tenant.TrialExpiresAt);
        var expectedMin = beforeCreation.AddDays(7);
        var expectedMax = afterCreation.AddDays(7);
        
        Assert.True(tenant.TrialExpiresAt >= expectedMin && tenant.TrialExpiresAt <= expectedMax);
    }
}
