using DAL_Celebrity_MSSQL;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
//using Microsoft.VisualStudio.Services.TestManagement.TestPlanning.WebApi;
using System;
using System.IO;
namespace ANC25_WEBAPI_DLL {
    public static class LifeEventsEndpoints
    {
        public static IEndpointRouteBuilder MapLifeEventsEndpoints(this IEndpointRouteBuilder builder)
        {
            var group = builder.MapGroup("/lifeevents");

            group.MapGet("/", (IRepository repo) =>
            {
                var events = repo.GetAllLifeEvents();
                return events ?? throw new ArgumentNullException("никакие события не найдены");
            });

            group.MapGet("/{id:int:min(1)}", (IRepository repo, int id) =>
            {
                var lifeEvent = repo.GetLifeEventById(id);
                return lifeEvent ?? throw new ArgumentException($"Событие {id} не найдено");
            });

            group.MapGet("/celebrities/{celebrityId:int:min(1)}", (IRepository repo, int celebrityId) =>
            {
                var events = repo.GetLifeEventsByCelebrityId(celebrityId);
                return events ?? throw new ArgumentException($"События для знаменитости {celebrityId} не найдены");
            });

            group.MapDelete("/{id:int:min(1)}", (IRepository repo, int id) =>
            {
                var lifeEvent = repo.GetLifeEventById(id);
                if (lifeEvent == null)
                {
                    throw new ArgumentException($"Событие {id} не найдено");
                }
                repo.DeleteLifeEvent(id);
                return Results.Ok($"Событие {id} удалено");
            });

            group.MapPost("/", (IRepository repo, LifeEvent lifeEvent) =>
            {
                repo.AddLifeEvent(lifeEvent);
                var events = repo.GetLifeEventsByCelebrityId(lifeEvent.CelebrityId);
                if (events == null)
                {
                    throw new InvalidOperationException("Ошибка добавления события");
                }
                return Results.Created($"/lifeevents/celebrities/{lifeEvent.CelebrityId}", events);
            });

            group.MapPut("/{id:int:min(1)}", (IRepository repo, int id, LifeEvent lifeEvent) =>
            {
                var existingEvent = repo.GetLifeEventById(id);
                if (existingEvent == null)
                {
                    throw new ArgumentException($"Событие {id} не найдено");
                }
                repo.UpdateLifeEvent(id, lifeEvent);
                return Results.Ok(lifeEvent);
            });

            return builder;
        }
    }
}
