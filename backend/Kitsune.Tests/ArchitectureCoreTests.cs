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
}
