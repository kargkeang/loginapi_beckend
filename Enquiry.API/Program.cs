using Enquiry.API.Model;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors();
builder.Services.AddCors(options =>
{
	options.AddPolicy(name: "allowCors",
		builder =>
		{
			builder.WithOrigins("https://localhost:4200", "http://localhost:4200")
				.AllowCredentials()
				.AllowAnyHeader()
				.AllowAnyMethod();
		});
});

/*
builder.Services.AddDbContext<EnquiryDbContext>(options =>
	options.UseSqlServer(builder.Configuration.GetConnectionString("EnquiryCon")));
builder.Services.AddDbContext<AppointmentDbContextcs>(options =>
	options.UseSqlServer(builder.Configuration.GetConnectionString("ApointmentCon")));
*/
builder.Services.AddDbContext<UserDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("userCon"))); 
    // ต้องเป็น "userCon" ตามในไฟล์ JSON ของคุณ
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
	app.UseSwagger(); // เพิ่มบรรทัดนี้เพื่อสร้างไฟล์ swagger.json
	app.UseSwaggerUI(); // เพิ่มบรรทัดนี้เพื่อแสดงหน้าเว็บ UI
	app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseCors("allowCors");

app.UseAuthorization();

app.MapControllers();

app.Run();
