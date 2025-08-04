using Microsoft.EntityFrameworkCore;
using OnlineEdu.DataAccess.Abstract;
using OnlineEdu.DataAccess.Repositories;
using OnlineEdu.Business.Concrete;
using OnlineEdu.Business.Abstract;
using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using OnlineEdu.DataAccess.Context;
using System.Text.Json.Serialization;
using OnlineEdu.DataAccess.Concrete;
using OnlineEduAPI.Extensions;
using OnlineEdu.Entity.Entities;
//using OnlineEdu.WepUI.Services.UserServices;



var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddServiceExtensions();
builder.Services.AddDbContext<OnlineEduContext>(opt =>
{
	opt.UseSqlServer(builder.Configuration.GetConnectionString("SqlConnection"));
});

builder.Services.AddIdentity<AppUser, AppRole>().AddEntityFrameworkStores<OnlineEduContext>();
//builder.Services.AddHttpClient();
//builder.Services.AddControllersWithViews();

builder.Services.AddAutoMapper(Assembly.GetExecutingAssembly());

/*builder.Services.AddControllers().AddJsonOptions(options =>
{
	options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
});*/



builder.Services.AddDbContext<OnlineEduContext>(options =>
	options.UseSqlServer(builder.Configuration.GetConnectionString("SqlConnection")));



builder.Services.AddControllers().AddJsonOptions(x => x.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles); ;
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
