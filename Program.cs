// ⭐️ CORREÇÃO 1: O 'using' deve ser a PRIMEIRA linha
using AttCadastro.Context;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ----------------------------------------------------
// REGISTRO DE SERVIÇOS
// ----------------------------------------------------

// ✅ Banco de dados (SQL Server)
builder.Services.AddDbContext<AgendaContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ConexaoPadrao"))
);

// ✅ MVC (Controllers + Views)
builder.Services.AddControllersWithViews();

// ✅ Sessão e Cache
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// ✅ Autorização (necessário para app.UseAuthorization)
builder.Services.AddAuthorization();

var app = builder.Build();

// ----------------------------------------------------
// CONFIGURAÇÃO DO PIPELINE
// ----------------------------------------------------

// ⚙️ Ambiente de Desenvolvimento — com tela de erro genérica
if (app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

// ❌ REMOVIDO: app.UseHttpsRedirection();  (não queremos HTTPS)
// ❌ REMOVIDO: app.UseHsts(); (também só para HTTPS)

// ✅ Mantém arquivos estáticos (CSS, JS, etc)
app.UseStaticFiles();

// ✅ Ativa o roteamento
app.UseRouting();

// ✅ Sessão e autorização
app.UseSession();
app.UseAuthorization();

// ✅ Define rota padrão
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Conta}/{action=Login}/{id?}"
);

app.Run();
