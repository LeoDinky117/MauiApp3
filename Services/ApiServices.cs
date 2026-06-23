using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;

using MauiApp3.Models;

namespace MauiApp3.Services
{
    public class ApiServices
    {

        private readonly HttpClient _httpClient;

        public ApiServices()
        {
            _httpClient = new HttpClient();
        }

        public async Task <List<Partido>> ObtenerPartidosAsync()
        {

            var url = "https://www.scorebat.com/video-api/v3/free-feed/?token=MzAxMTA4XzE3ODExNDUwMTJfYzM4ZjBkM2ViMzMyYjYwYjk0OTExOWUzM2YwYmFhMzQxOTNlMTk1MA====";
            var respuesta = await _httpClient.GetFromJsonAsync<ApiResponse>(url);



            return respuesta?.Response?.Select(p => new Partido
            {
                Titulo = p.Title,
                Fecha = p.Date,
                Liga = p.Competition,
                Miniatura = p.Thumbnail,
                VideoURL = p.MatchViewUrl
            }).ToList() ?? new();

        }

        private class ApiResponse
        {
            public List<MatchInfo> Response { get; set; }
        }

        private class MatchInfo
        {
            public string Title { get; set; }
            public string Date { get; set; }
            public string Competition { get; set; }
            public string Thumbnail { get; set; }
            public string MatchViewUrl { get; set; }
        }
    }
}