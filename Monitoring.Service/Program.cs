using System.Net.Http.Headers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Best Practice açısından mikroservislerde ayrı bir monitöring servis olması daha iyidir
builder.Services.AddControllers();
builder.Services.AddHealthChecksUI(settings =>
{
    settings.AddHealthCheckEndpoint("ServiceA", "https://localhost:7184/health"); // Monitörize edilecek servislerin isimlerini ve adres bilgileri
    settings.AddHealthCheckEndpoint("ServiceB", "https://localhost:7047/health");
    // Default süresi 10 saniye parametre ayarı yapmazsak. Sistemi de çok yormamak için 30 saniyede bir kontrol edilecek 
    //şekilde aayarlayabiliriz
    settings.SetEvaluationTimeInSeconds(3); // servislerin kaç saniyelik sürelerde kontrol edilmesi gerektiğini ayarlarız
    settings.SetApiMaxActiveRequests(3); // Aynı anda kaç tane maksimum etkin istek olabileceğini bildiririz
    // Eğer jwt gibi token göndermemiz gerekiyorsa, yani kimlik doğrulama yapmamız gerekliyse
    /*
    settings.ConfigureApiEndpointHttpclient((serviceProvider, httpClient) =>
    {
        httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer",
            "...");
    });*/
}).AddPostgreSqlStorage("Server=localhost;Database=HealtCheckUIDb;User Id=postgres;password=Umut135.;port=5433");
builder.Services.AddOpenApi();
// Seq, datalog gibi veri görselleştirme araçlarına da verileri gönderebiliriz
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHealthChecksUI(opt => opt.UIPath = "/health-ui");
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();