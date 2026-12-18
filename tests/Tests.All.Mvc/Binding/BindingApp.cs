// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Wrap.Json;

namespace Wrap.Mvc.Binding_Tests;

/// <summary>
/// Runs the controllers in this folder in a real MVC app on a free local port, so the binders are called as MVC calls them.
/// </summary>
public sealed class BindingApp : IAsyncLifetime
{
	private WebApplication? app;

	private HttpClient? client;

	public async ValueTask InitializeAsync()
	{
		var builder = WebApplication.CreateBuilder();
		_ = builder.Logging.ClearProviders();
		_ = builder.WebHost.UseUrls("http://127.0.0.1:0");
		_ = builder.Services
			.AddControllers(o =>
			{
				o.ModelBinderProviders.Insert(0, new CustomBinderProvider());
				o.ModelBinderProviders.AddWrapModelBinders();
			})
			.AddJsonOptions(o => o.JsonSerializerOptions.Converters.AddWrapConverters())
			.AddApplicationPart(typeof(BindingApp).Assembly);

		app = builder.Build();
		_ = app.MapControllers();
		await app.StartAsync();

		client = new() { BaseAddress = new(app.Urls.Single()) };
	}

	/// <summary>
	/// Post <paramref name="form"/>, or send it as the query string if <paramref name="shape"/> is <c>query</c>.
	/// </summary>
	/// <param name="controller">Controller route.</param>
	/// <param name="shape">Action route.</param>
	/// <param name="form">Form or query values, for example <c>Values[0]=1&amp;Values[1]=2</c>.</param>
	/// <returns>The status code, then the bound value and whether ModelState is valid.</returns>
	public Task<string> SendAsync(string controller, string shape, string form) =>
		SendAsync(shape == "query"
			? new(HttpMethod.Get, new Uri($"/{controller}/{shape}?{form}", UriKind.Relative))
			: new(HttpMethod.Post, new Uri($"/{controller}/{shape}", UriKind.Relative))
			{
				Content = new StringContent(form, new System.Net.Http.Headers.MediaTypeHeaderValue("application/x-www-form-urlencoded"))
			});

	private async Task<string> SendAsync(HttpRequestMessage message)
	{
		var ct = TestContext.Current.CancellationToken;
		using var request = message;
		using var response = await client!.SendAsync(request, ct);

		return $"{(int)response.StatusCode} {(response.IsSuccessStatusCode ? await response.Content.ReadAsStringAsync(ct) : string.Empty)}".Trim();
	}

	/// <summary>
	/// Send <paramref name="value"/> as the <c>X-Value</c> header, or with no header if it is <see langword="null"/>.
	/// </summary>
	/// <param name="controller">Controller route.</param>
	/// <param name="value">Header value.</param>
	/// <returns>The status code, then the bound value and whether ModelState is valid.</returns>
	public Task<string> SendHeaderAsync(string controller, string? value)
	{
		var request = new HttpRequestMessage(HttpMethod.Get, new Uri($"/{controller}/header", UriKind.Relative));
		if (value is not null)
		{
			request.Headers.Add("X-Value", value);
		}

		return SendAsync(request);
	}

	/// <summary>
	/// Post <paramref name="json"/> as the request body.
	/// </summary>
	/// <param name="controller">Controller route.</param>
	/// <param name="json">JSON body.</param>
	/// <returns>The status code, then the bound value and whether ModelState is valid.</returns>
	public Task<string> SendBodyAsync(string controller, string json) =>
		SendAsync(new(HttpMethod.Post, new Uri($"/{controller}/body", UriKind.Relative))
		{
			Content = new StringContent(json, new System.Net.Http.Headers.MediaTypeHeaderValue("application/json"))
		});

	public async ValueTask DisposeAsync()
	{
		client?.Dispose();
		if (app is not null)
		{
			await app.DisposeAsync();
		}
	}
}
