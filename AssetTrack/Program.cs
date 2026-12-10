using AssetTrack.Components;
using AssetTrack.Data;
using AssetTrack.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.DataProtection;
var builder=WebApplication.CreateBuilder(args);
var folder=builder.Configuration["DATA_DIR"] ?? "App_Data"; Directory.CreateDirectory(folder);
builder.Services.AddDataProtection().PersistKeysToFileSystem(new DirectoryInfo(Path.Combine(folder,"keys")));
builder.Services.AddDbContextFactory<AppDb>(o=>o.UseSqlite($"Data Source={Path.Combine(folder,"inventory.db")}"));
builder.Services.AddIdentity<IdentityUser,IdentityRole>().AddEntityFrameworkStores<AppDb>().AddDefaultTokenProviders();
builder.Services.ConfigureApplicationCookie(o=>{o.LoginPath="/login";o.AccessDeniedPath="/denied";});
builder.Services.AddAuthorization();builder.Services.AddCascadingAuthenticationState();
builder.Services.AddRazorComponents().AddInteractiveServerComponents();builder.Services.AddScoped<Inventory>();
builder.Services.AddSingleton<WarrantyOutbox>();
builder.Services.AddHostedService<WarrantyWorker>();
var app=builder.Build();
using(var scope=app.Services.CreateScope()){
 var db=scope.ServiceProvider.GetRequiredService<AppDb>(); await db.Database.EnsureCreatedAsync();
 var roles=scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>(); foreach(var role in new[]{"Admin","User"}) if(!await roles.RoleExistsAsync(role)) await roles.CreateAsync(new IdentityRole(role));
 var users=scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>(); var email=builder.Configuration["ADMIN_EMAIL"]??"admin@example.test";
 if(await users.FindByNameAsync(email)==null){var password=builder.Configuration["ADMIN_PASSWORD"]??throw new InvalidOperationException("Set ADMIN_PASSWORD before startup.");var user=new IdentityUser{UserName=email,Email=email};var result=await users.CreateAsync(user,password);if(!result.Succeeded)throw new InvalidOperationException(string.Join("; ",result.Errors.Select(e=>e.Description)));await users.AddToRoleAsync(user,"Admin");}
 if(!await db.Devices.AnyAsync()&&!await db.Employees.AnyAsync()){for(int i=1;i<=8;i++)db.Devices.Add(new Device{Name=$"Sample device {i}",AssetTag=$"IT-{i:000}",Category=i%2==0?"Laptop":"Monitor",WarrantyExpiration=DateTime.Today.AddDays(i*15)});for(int i=1;i<=5;i++)db.Employees.Add(new Employee{FullName=$"Sample Employee {i}",Email=$"employee{i}@example.test",Department="Operations"});await db.SaveChangesAsync();}
}
if(!app.Environment.IsDevelopment())app.UseExceptionHandler("/error");
app.UseStaticFiles();app.UseAuthentication();app.UseAuthorization();app.UseAntiforgery();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();app.MapGet("/health",()=>Results.Ok("healthy"));app.Run();
