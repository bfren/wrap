// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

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
			.AddControllers(o => o.ModelBinderProviders.AddWrapModelBinders())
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
	public async Task<string> SendAsync(string controller, string shape, string form)
	{
		var ct = TestContext.Current.CancellationToken;
		using var content = new StringContent(form, new System.Net.Http.Headers.MediaTypeHeaderValue("application/x-www-form-urlencoded"));
		using var response = shape == "query"
			? await client!.GetAsync(new Uri($"/{controller}/{shape}?{form}", UriKind.Relative), ct)
			: await client!.PostAsync(new Uri($"/{controller}/{shape}", UriKind.Relative), content, ct);

		return $"{(int)response.StatusCode} {(response.IsSuccessStatusCode ? await response.Content.ReadAsStringAsync(ct) : string.Empty)}".Trim();
	}

	public async ValueTask DisposeAsync()
	{
		client?.Dispose();
		if (app is not null)
		{
			await app.DisposeAsync();
		}
	}
}
