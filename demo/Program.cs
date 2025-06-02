using Juice.Storage.Authorization;
using Juice.Storage.Extensions;

var builder = WebApplication.CreateBuilder(args);



// Configure services
builder.AddStorage(builder.Configuration.GetSection("HD:Station:Storage"));
builder.AddStorageMaintainServices(builder.Configuration.GetSection("HD:Station:Storage:Maintain"), (storageOptions) =>
{
    builder.Configuration.GetSection("HD:Station:Storage").Bind(storageOptions);
});


// Add services to the container.
builder.Services.AddHdMvc(builder.Configuration);

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(StoragePolicies.CreateFile, policy =>
    {
        policy.RequireAssertion(_ => true);
    });
    options.AddPolicy(StoragePolicies.DownloadFile, policy =>
    {
        policy.RequireAssertion(_ => true);
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseForwardedHeaders();

    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    //app.UseHsts();
}
else
{
    app.UseForwardedHeaders();
}


//Configure middleware

//app.UseHttpsRedirection();
app.UseStatusCodePagesWithReExecute("/error/{0}");
app.UseAudit("station", app.Configuration.GetSection("HD:Station:Audit"));
app.UseStaticFiles();

app.UseHdModules(builder.Environment);

app.UseStorage(options =>
{
    builder.Configuration.GetSection("HD:Station:Storage").Bind(options);
});

app.Run();
