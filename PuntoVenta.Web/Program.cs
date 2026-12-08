using Microsoft.AspNetCore.Localization;
using PuntoVenta.Application; 
using PuntoVenta.Infrastructure;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);



// Add services to the container.
builder.Services.AddControllersWithViews(o =>
{        // Mensajes del enlazador de modelos en español
    var mp = o.ModelBindingMessageProvider;
    mp.SetValueMustNotBeNullAccessor( _ => "El campo es obligatorio."
    );
    mp.SetValueIsInvalidAccessor(v => $"El valor '{v}' no es válido.");
    mp.SetAttemptedValueIsInvalidAccessor((v, campo) => $"El valor '{v}' no es válido para {campo}.");
    mp.SetValueMustBeANumberAccessor(campo => $"El campo {campo} debe ser un número.");

}


);

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();

var app = builder.Build();



// Cultura de República Dominicana: moneda RD$ y punto decimal
var cultura = new CultureInfo("es-DO");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(cultura),
    SupportedCultures = new[] { cultura },
    SupportedUICultures = new[] { cultura }
});


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();