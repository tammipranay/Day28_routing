using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
//Registerting our Custom Constraint
builder.Services.AddRouting(Options =>
{
    Options.ConstraintMap.Add("even", typeof(EvenConstraint));
    Options.ConstraintMap.Add("odd", typeof(OddConstraint));
    Options.ConstraintMap.Add("any", typeof(AnyConstraint));
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
// Adding custome routing Endpoints
app.MapControllerRoute(
     name: "even",
    pattern: "number/even/{id:even}",
    defaults: new { controller = "Home", action = "EvenOnly" });
app.MapControllerRoute(
    name: "odd",
    pattern: "number/odd/{id:odd}",
    defaults: new { controller = "Home", action = "OddOnly" });
app.MapControllerRoute(
    name: "any",
    pattern: "number/any/{id:any}",
    defaults: new { controller = "Home", action = "AnyID" });
app.MapControllerRoute(
    name: "special",
    pattern: "number/special",
    defaults: new { controller = "Home", action = "Special" }
);

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
