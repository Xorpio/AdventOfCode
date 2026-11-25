using Microsoft.JSInterop;

namespace AdventOfCode.Web.Services;

public class LocalStorageService(IJSRuntime js)
{
    public async Task SetAsync(string key, string value)
        => await js.InvokeVoidAsync("localStorageSet", key, value);

    public async Task<string?> GetAsync(string key)
        => await js.InvokeAsync<string?>("localStorageGet", key);

    public async Task RemoveAsync(string key)
        => await js.InvokeVoidAsync("localStorageRemove", key);
}
