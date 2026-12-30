using Microsoft.EntityFrameworkCore;
using Project_IT_STEP.Data;
using Project_IT_STEP.ENUM;
using Project_IT_STEP.Interfaces;
using Project_IT_STEP.Models;

namespace Project_IT_STEP.Services;

internal class ProviderService : IProviderService
{
    public List<AiProvider> GetProviders()
    {
        using var db = new DataContext();
        return db.AiProviders.AsNoTracking().ToList();
    }

    public bool AddProvider(string name, ProviderType type, string url, string apiKey, bool isLocal)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(url))
            return false;

        using var db = new DataContext();
        if (db.AiProviders.Any(p => p.Name.ToLower() == name.Trim().ToLower()))
            return false;

        db.AiProviders.Add(new AiProvider
        {
            Name = name.Trim(),
            Type = type,
            Url = url.Trim(),
            ApiKey = apiKey.Trim(),
            IsLocal = isLocal
        });
        db.SaveChanges();
        return true;
    }

    public bool DeleteProvider(int providerId)
    {
        using var db = new DataContext();
        var provider = db.AiProviders.Find(providerId);
        if (provider is null) return false;
        db.AiProviders.Remove(provider);
        db.SaveChanges();
        return true;
    }

    public List<string> GetModels(int providerId)
    {
        using var db = new DataContext();
        var provider = db.AiProviders.AsNoTracking().FirstOrDefault(p => p.Id == providerId);
        return provider is null ? [] : ModelFetcher.Fetch(provider);
    }

    public bool SetModel(int providerId, string model)
    {        
        if (string.IsNullOrWhiteSpace(model)) return false;
        using var db = new DataContext();
        var provider = db.AiProviders.Find(providerId);
        if (provider is null) return false;


        provider.Model = model;
        db.SaveChanges();
        return true;
    }

    public bool SetActive(int providerId)
    {
        using var db = new DataContext();

        var providers = db.AiProviders.ToList();
        if (providers.All(p => p.Id != providerId)) return false;

        foreach (var p in providers)
            p.IsActive = p.Id == providerId;
        db.SaveChanges();
        return true;
    }

    public AiProvider? GetActive()
    {
        using var db = new DataContext();
        return db.AiProviders.AsNoTracking().FirstOrDefault(p => p.IsActive);
    }
}