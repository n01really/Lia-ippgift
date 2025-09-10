using System;
using Lia_ippgift.src.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Lia_ippgift.src.Internal;

namespace Lia_ippgift.src.Ctaegories
{
    // Klass som hanterar uppdatering av en kategori via ett API-endpoint
    public class UppdateCategory : IEndpoint
    {
        // Egenskap för kategorins namn
        public string Name { get; set; }
        // Egenskap för kategorins beskrivning
        public string Description { get; set; }

        // Metod som mappar endpointen "/categories/{id}" till Handle-metoden för PUT-anrop
        public static void MapEndpoint(IEndpointRouteBuilder app) => app
            .MapPut("/categories/{id}", Handle) // Kopplar PUT-anrop med id till Handle
            .WithTags("Categories")             // Lägger till taggen "Categories" för OpenAPI-dokumentation
            .WithName("UpdateCategory");        // Namnger endpointen

        // Metod som hanterar själva uppdateringen av en kategori baserat på id
        public static async Task<IResult> Handle(int id, UppdateCategory request, [FromServices] Dbcontext _db)
        {
            // Försöker hitta kategorin med angivet id i databasen
            var category = await _db.Categories.FindAsync(id);
            // Om kategorin inte finns, returnera 404 Not Found
            if (category == null)
                return Results.NotFound();

            // Uppdaterar kategorins namn och beskrivning med värden från request
            category.Name = request.Name;
            category.Description = request.Description;

            // Sparar ändringarna asynkront till databasen
            await _db.SaveChangesAsync();
            // Returnerar den uppdaterade kategorin med HTTP-status 200 OK
            return Results.Ok(category);
        }
    }
}
