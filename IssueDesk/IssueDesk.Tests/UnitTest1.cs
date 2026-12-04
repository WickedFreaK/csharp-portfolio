using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;

namespace IssueDesk.Tests;

public class BasicApiTests : IClassFixture<WebApplicationFactory<Program>>{

    private readonly HttpClient client;

    public BasicApiTests(WebApplicationFactory<Program> factory){
        client = factory.CreateClient();
    }


    [Fact]
    public async Task Root_ReturnsRunningMessage(){
        HttpResponseMessage response = await client.GetAsync("/");
        string body = await response.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("IssueDesk is running", body);
    }


    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CreateIssue_InvalidTitle_ReturnsBadRequest(string? title){
        var request = new { title, description = "Valid description" };
        HttpResponseMessage response = await client.PostAsJsonAsync("/issues", request);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateIssue_InvalidPriority_ReturnsBadRequest(){
        var request = new { title = "Valid Title", description = "Valid description", priority = 555 };
        HttpResponseMessage response = await client.PostAsJsonAsync("/issues", request);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateIssue_ReturnsCreated(){
        var request = new { title = "Valid Title", description = "Valid description", priority = 0 };
        HttpResponseMessage response = await client.PostAsJsonAsync("/issues", request);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }


}