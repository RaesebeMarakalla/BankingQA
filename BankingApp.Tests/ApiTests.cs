using NUnit.Framework;
using RestSharp;
using System.Net;
using System.Text.Json;

namespace BankingApp.Tests;

[TestFixture]
public class ApiTests
{
    [Test]
    [Category("API")]
    public async Task GetPost_ExistingPost_ReturnsOk()
    {
        // Arrange
        var client = new RestClient(
            "https://jsonplaceholder.typicode.com");

        var request = new RestRequest("/posts/1", Method.Get);

        // Act
        RestResponse response = await client.ExecuteAsync(request);

        // Assert
        Assert.That(response.StatusCode,
            Is.EqualTo(HttpStatusCode.OK));

        Assert.That(response.Content,
            Is.Not.Null.And.Not.Empty);

        using JsonDocument document =
            JsonDocument.Parse(response.Content!);

        int userId = document.RootElement
            .GetProperty("userId")
            .GetInt32();

        int postId = document.RootElement
            .GetProperty("id")
            .GetInt32();

        string title = document.RootElement
            .GetProperty("title")
            .GetString()!;


        Assert.That(userId, Is.EqualTo(1));
        Assert.That(postId, Is.EqualTo(1));
        Assert.That(title, Is.Not.Empty);
    }

    [Test]
    [Category("API")]
    [Category("Negative")]
    public async Task GetPost_NonExistingPost_ReturnsNotFound()
    {
        // Arrange
        var client = new RestClient(
            "https://jsonplaceholder.typicode.com");

        var request = new RestRequest("/posts/999999", Method.Get);

        // Act
        RestResponse response = await client.ExecuteAsync(request);

        // Assert
        Assert.That(response.StatusCode,
            Is.EqualTo(HttpStatusCode.NotFound));
    }
    [Test]
    [Category("API")]
    public async Task CreatePost_ValidData_ReturnsCreated()
    {
        // Arrange
        var client = new RestClient(
            "https://jsonplaceholder.typicode.com");

        var request = new RestRequest("/posts", Method.Post);

        var postData = new
        {
            title = "My first API test",
            body = "Learning POST requests with RestSharp",
            userId = 1
        };

        request.AddJsonBody(postData);

        // Act
        RestResponse response = await client.ExecuteAsync(request);

        // Assert
        Assert.That(response.StatusCode,
            Is.EqualTo(HttpStatusCode.Created));
        Assert.That(response.Content, Is.Not.Null.And.Not.Empty);
        using JsonDocument document =
        JsonDocument.Parse(response.Content!);

        int returnedId = document.RootElement
            .GetProperty("id")
            .GetInt32();

        int returnedUserId = document.RootElement
            .GetProperty("userId")
            .GetInt32();

        string returnedTitle = document.RootElement
            .GetProperty("title")
            .GetString()!;


        string returnedBody = document.RootElement
            .GetProperty("body")
            .GetString()!;


        Assert.That(returnedId, Is.GreaterThan(0));

        Assert.That(returnedUserId, Is.EqualTo(postData.userId));

        Assert.That(returnedTitle, Is.EqualTo(postData.title));

        Assert.That(returnedBody, Is.EqualTo(postData.body));
    }

    [Test]
    [Category("API")]
    [Category("Negative")]
    public async Task CreatePost_EmptyBody_ObservesApiResponse()
    {
        // Arrange
        var client = new RestClient(
            "https://jsonplaceholder.typicode.com");

        var request = new RestRequest("/posts", Method.Post);
        // Act
        RestResponse response = await client.ExecuteAsync(request);
        // Investigate
        Console.WriteLine($"Status code: {response.StatusCode}");
        Console.WriteLine($"Response body: {response.Content}");
    }

    [Test]
    [Category("API")]
    [Category("Negative")]
    public async Task Get_InvalidEndpoint_ReturnsNotFound()
    {
        // Arrange
        var client = new RestClient(
            "https://jsonplaceholder.typicode.com");

        var request = new RestRequest(
            "/invalid-endpoint", Method.Get);

            // Act
        RestResponse response = await client.ExecuteAsync(request);

        Assert.That(response.StatusCode,
        Is.EqualTo(HttpStatusCode.NotFound));
    }

    [Test]
    [Category("API")]
    [Category("Negative")]
    public async Task GetPost_InvalidIdFormat_HandlesRequest()
    {
        // Arrange
        var client = new RestClient(
            "https://jsonplaceholder.typicode.com");

        var request = new RestRequest("/posts/abc", Method.Get);
        // Act
        RestResponse response = await client.ExecuteAsync(request);


        Assert.That(response.StatusCode,
        Is.EqualTo(HttpStatusCode.NotFound));

    }
}