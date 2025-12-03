using TalentMapIA.Application.Interfaces;
using TalentMapIA.Application.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<IAssessmentService, AssessmentService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddOpenApi();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapControllers();
app.Run();

 
