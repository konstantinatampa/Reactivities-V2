using Microsoft.EntityFrameworkCore;
using Persistence;

var builder = WebApplication.CreateBuilder(args);//Αρχικοποιεί τον builder για να ξεκινήσει το "στήσιμο" της εφαρμογής. Ο builder παρέχει πρόσβαση στη ρύθμιση εξαρτήσεων (DI), ρυθμίσεις αρχείου appsettings.json, logging, κ.λπ.

// Add services to the container.

builder.Services.AddControllers();//Καταχωρεί τα Controllers στο σύστημα. Είναι απαραίτητο για ένα API που βασίζεται σε controllers.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

builder.Services.AddDbContext<AppDbContext>(opt =>
{
    opt.UseSqlite(builder.Configuration.GetConnectionString("defaultConnection"));
});
//Εγγράφει το AppDbContext στο Dependency Injection container.Ορίζει πως θα χρησιμοποιεί SQLite ως βάση δεδομένων.Διαβάζει το connection string από το αρχείο appsettings.json με το κλειδί "defaultConnection".
var app = builder.Build();
//Κατασκευάζει την εφαρμογή με βάση όσα ορίστηκαν παραπάνω.

// Configure the HTTP request pipeline.



app.MapControllers();
//Ενεργοποιεί τη χαρτογράφηση των HTTP endpoints στους Controllers (π.χ. GET, POST routes κ.λπ.).
using var scope = app.Services.CreateScope();
var services = scope.ServiceProvider;

try
{
    var context = services.GetRequiredService<AppDbContext>();
    await context.Database.MigrateAsync();
    await Dbinitializer.SeedData(context);
}
catch(Exception ex)
{
    var logger = services.GetRequiredService<ILogger<Program>>();
    logger.LogError(ex, "An error occured during migration");
}
app.Run();
//Ξεκινά την εφαρμογή και αρχίζει να "ακούει" HTTP αιτήματα.