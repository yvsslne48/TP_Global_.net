//using Video_1.Services;
//using Video_1.Filters;   // nouveau


//var builder = WebApplication.CreateBuilder(args);

//// Add services to the container.
//builder.Services.AddControllersWithViews();
////injection de DEp    (injecté un obj tji nichan hna
//builder.Services.AddSession();
//builder.Services.AddScoped<ISessionManagerService, SessionManagerService>();
////possibiliter que nous pouvons donner a une classe A de travaillere avec une instance de class B, Sans l'instancier
//var app = builder.Build();

////MidleWare

//// enregistrer les filtres
//builder.Services.AddScoped<AuthFilter>();
//builder.Services.AddScoped<ThemeCookieFilter>();
//builder.Services.AddScoped<LoggingFilter>();

//// si tu veux les appliquer globalement :
//builder.Services.AddControllersWithViews(options =>
//{
//    options.Filters.Add<AuthFilter>();
//    options.Filters.Add<ThemeCookieFilter>();
//    options.Filters.Add<LoggingFilter>();
//});




//// Configure the HTTP request pipeline.
//if (!app.Environment.IsDevelopment())
//{
//    app.UseExceptionHandler("/Home/Error");
//    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
//    app.UseHsts();
//}

//app.UseHttpsRedirection();
//app.UseSession(); //verif la presence de cookie de session  ID dans la requete
//                  //SI exist --> recupérer la session 
//                  //Si non créer une nouvelle session 
//app.UseRouting();

//app.UseAuthorization();

//app.MapStaticAssets();

//app.MapControllerRoute(
//    name: "default",
//    pattern: "{controller=Todos}/{action=Index}/{id?}")
//    .WithStaticAssets();


//app.Run();


using Video_1.Services;
using Video_1.Filters;

var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddSession();
builder.Services.AddScoped<ISessionManagerService, SessionManagerService>();

// enregistrer les filtres pour DI
builder.Services.AddScoped<AuthFilter>();
builder.Services.AddScoped<ThemeCookieFilter>();
builder.Services.AddScoped<LoggingFilter>();

builder.Services.AddControllersWithViews(options =>
{
    // filtres globaux, appliqués sur tout
    options.Filters.Add<AuthFilter>();
    options.Filters.Add<ThemeCookieFilter>();
    options.Filters.Add<LoggingFilter>();
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseSession(); // important avant UseRouting/UseAuthorization
app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Todos}/{action=Index}/{id?}");

app.Run();
