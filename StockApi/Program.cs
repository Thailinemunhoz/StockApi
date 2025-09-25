using StockApi.Configuration;
using StockApi.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Adicionando os serviços ao cont�iner.
builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>();

// Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddAutoMapper(cfg => { }, typeof(ConfigurationMapping));

// Registrando serviços e reposit�rios
ConfigurationIoc.IocAddTransientService(builder.Services);
ConfigurationIoc.IocAddTransientRepository(builder.Services);

var app = builder.Build();

app.UseMiddleware<CustomErrorMiddleware>();

// Configurações de middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
