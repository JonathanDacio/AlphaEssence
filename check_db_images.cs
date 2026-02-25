using System;
using System.Linq;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using AlphaEssence.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Builder;
using AlphaEssence.Domain.Entities;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AlphaEssenceContext>(options =>
    options.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=AlphaEssence_Audit_Complete;Trusted_Connection=True;MultipleActiveResultSets=true"));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AlphaEssenceContext>();
    var products = context.Suplementos.ToList();
    
    Console.WriteLine("ID | Nome | ImagemUrl");
    foreach (var p in products)
    {
        Console.WriteLine($"{p.Id} | {p.Nome} | {p.ImagemUrl}");
    }
}
