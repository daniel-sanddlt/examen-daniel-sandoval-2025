using ApiExamen.Abstracciones;
using ApiExamen.Models;
using System;
using System.Collections.Generic;
using System.Net.Http;        // <- opcional pero recomendado
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace ApiExamen.Infra;

public sealed class WebServiceExamenStrategy : IExamenAccessStrategy
{
    private readonly HttpClient _http;
    private readonly string _baseUrl;
    private static readonly JsonSerializerOptions JsonOpts = new() { PropertyNameCaseInsensitive = true };

    public WebServiceExamenStrategy(HttpClient httpClient, string baseUrl)
    {
        _http = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _baseUrl = baseUrl?.TrimEnd('/') ?? throw new ArgumentNullException(nameof(baseUrl));

        // Opcional: sugerir al servidor que queremos JSON
        if (!_http.DefaultRequestHeaders.Accept.Contains(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json")))
            _http.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
    }

    public async Task<bool> AgregarExamen(Examen examen, CancellationToken ct = default)
    {
        var resp = await _http.PostAsJsonAsync($"{_baseUrl}/examen", examen, JsonOpts, ct);
        return resp.IsSuccessStatusCode;
    }

    public async Task<bool> ActualizarExamen(Examen examen, CancellationToken ct = default)
    {
        var resp = await _http.PutAsJsonAsync($"{_baseUrl}/examen/{examen.Id}", examen, JsonOpts, ct);
        return resp.IsSuccessStatusCode;
    }

    public async Task<bool> EliminarExamen(int id, CancellationToken ct = default)
    {
        var resp = await _http.DeleteAsync($"{_baseUrl}/examen/{id}", ct);
        return resp.IsSuccessStatusCode;
    }

    public async Task<IReadOnlyList<Examen>> ConsultarExamen(int? id = null, string? nombre = null, string? descripcion = null, CancellationToken ct = default)
    {
        var qs = new List<string>();
        if (id is not null) qs.Add($"id={id}");
        if (!string.IsNullOrWhiteSpace(nombre)) qs.Add($"nombre={Uri.EscapeDataString(nombre)}");
        if (!string.IsNullOrWhiteSpace(descripcion)) qs.Add($"descripcion={Uri.EscapeDataString(descripcion)}");

        var url = $"{_baseUrl}/examen" + (qs.Count > 0 ? "?" + string.Join("&", qs) : "");
        var resp = await _http.GetAsync(url, ct);
        resp.EnsureSuccessStatusCode();

        var data = await resp.Content.ReadFromJsonAsync<List<Examen>>(JsonOpts, ct);
        return data ?? new List<Examen>();
    }
}
