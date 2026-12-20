using DigitalMarketingAgency.BLL.Extensions;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Localization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options =>
{
    // Every action requires a signed-in user unless it is marked [AllowAnonymous].
    options.Filters.Add(new AuthorizeFilter());
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
});

// DbContext, Identity and all business services live behind this single call.
builder.Services.AddBusinessLayer(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/Home/Error", "?code={0}");
app.UseHttpsRedirection();
app.UseStaticFiles();

// Fixed culture so that decimal numbers ("1500.50") and dates bind the same way as HTML inputs submit them.
var culture = new RequestLocalizationOptions()
    .SetDefaultCulture("en-US")
    .AddSupportedCultures("en-US")
    .AddSupportedUICultures("en-US");
app.UseRequestLocalization(culture);

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

try
{
    await app.Services.InitializeDatabaseAsync();
}
catch (Exception ex)
{
    // Keep the site running so the real error is visible; most often this is a SQL Server / LocalDB connection problem.
    app.Logger.LogCritical(ex, "Database initialization failed. Check ConnectionStrings:DefaultConnection in appsettings.json and that SQL Server / LocalDB is installed and running.");
}

app.Run();
