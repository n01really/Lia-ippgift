using Lia_ippgift.src.Data;

namespace Lia_ippgift.src.Events
{
    public class CreateEventRequest 
    {
        public Guid Id { get; set; }
        public string EventName { get; set; }

        public DateTime EventDate { get; set; }

        public string Location { get; set; }

        public string Description { get; set; }


        public static void MapEndpoint(IEndpointRouteBuilder app) => app
            .MapPost("/events", async (CreateEventRequest request, CreateEventHandler handler) =>
            {
                var result = await handler.Handle(request);
                return Results.Created($"/events/{result.EventName}", result);
            })
            .WithTags("Events")
            .WithName("CreateEvent")
            .WithOpenApi();
    }

    public class CreateEventHandler
    {
        private readonly Dbcontext _dbcontext;
        public CreateEventHandler(Dbcontext dbcontext) => _dbcontext = dbcontext;

        public async Task<Event> Handle(CreateEventRequest request)
        {
            var entity = new Event
            {
                EventName = request.EventName,
                EventDate = request.EventDate,
                Location = request.Location,
                Description = request.Description
            };
            _dbcontext.Events.Add(entity);
            await _dbcontext.SaveChangesAsync();
            return entity;
        }
    }
}

