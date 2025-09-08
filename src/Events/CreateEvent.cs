using System;
using Lia_ippgift.src.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Lia_ippgift.src.Internal;

namespace Lia_ippgift.src.Events
{
    public class CreateEvent : IEndpoint
    {
        public static void MapEndpoint(IEndpointRouteBuilder app) =>
            app.MapPost("/events", Handle)
            .WithTags("Events")
            .WithName("CreateEvent");

        public record Request (string Name, DateTime Date, string Location, string Description, int CategoryId);

        public static async Task<Event> Handle(Request request, Dbcontext _db)
        {
            // Check that the category exists
            var category = await _db.Categories.FindAsync(request.CategoryId);
            if (category == null)
                throw new Exception("Category not found");

            var entity = new Event
            {
                EventName = request.Name,
                EventDate = request.Date,
                Location = request.Location,
                Description = request.Description,
                CategoryId = request.CategoryId,
                Category = category
            };

            _db.Events.Add(entity);
            await _db.SaveChangesAsync();
            return entity;
        }
    }
}
