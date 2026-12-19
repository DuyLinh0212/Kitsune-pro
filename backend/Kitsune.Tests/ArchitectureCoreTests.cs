using Kitsune.Application.Common.Pagination;
using Kitsune.Infrastructure.Persistence;
using Xunit;

namespace Kitsune.Tests;

public sealed class ArchitectureCoreTests
{
    [Fact]
    public void NormalizeConnectionString_ParsesNeonPoolerUri()
    {
        const string sampleUri = "postgresql://demo_user:demo_pass@ep-demo-pooler.aws.neon.tech/Kitsune-staging?sslmode=require&channel_binding=require";

        var normalized = PostgresConnectionStringResolver.NormalizeConnectionString(sampleUri);

        Assert.Contains("Host=ep-demo-pooler.aws.neon.tech", normalized);
        Assert.Contains("Database=Kitsune-staging", normalized);
        Assert.Contains("SSL Mode=Require", normalized);
        Assert.Contains("No Reset On Close=True", normalized);
    }

    [Fact]
    public void PagedRequest_ClampsOutOfRangeValues()
    {
        var request = new PagedRequest(Page: 0, PageSize: 200);

        Assert.Equal(1, request.NormalizedPage);
        Assert.Equal(PagedRequest.MaxPageSize, request.NormalizedPageSize);
        Assert.Equal(0, request.Offset);
    }

    [Fact]
    public void ResolveTargetConnectionString_SelectsMatchingDatabaseTarget()
    {
        const string localUri = "postgresql://postgres:demo@localhost:5432/Kitsune-local";
        const string stagingUri = "postgresql://demo:demo@ep-staging.aws.neon.tech/Kitsune-staging";
        const string prodUri = "postgresql://demo:demo@ep-prod.aws.neon.tech/Kitsune-production";

        var (localConn, localTarget) = PostgresConnectionStringResolver.ResolveTargetConnectionString(
            "local", localUri, stagingUri, prodUri, null);
        var (stagingConn, stagingTarget) = PostgresConnectionStringResolver.ResolveTargetConnectionString(
            "staging", localUri, stagingUri, prodUri, null);
        var (fallbackConn, fallbackTarget) = PostgresConnectionStringResolver.ResolveTargetConnectionString(
            "local", "", stagingUri, prodUri, null);

        Assert.Equal(Domain.Enums.DatabaseTargetEnvironment.Local, localTarget);
        Assert.Contains("Database=Kitsune-local", localConn);
        Assert.Equal(Domain.Enums.DatabaseTargetEnvironment.Staging, stagingTarget);
        Assert.Contains("Database=Kitsune-staging", stagingConn);
        Assert.Equal(Domain.Enums.DatabaseTargetEnvironment.Local, fallbackTarget);
        Assert.Contains("Database=Kitsune-production", fallbackConn);
    }
}
