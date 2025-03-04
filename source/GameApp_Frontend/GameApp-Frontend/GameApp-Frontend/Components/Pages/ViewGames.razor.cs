using GameApp_Frontend.Components.Common;
using Models;
using System.Net.Http;

namespace GameApp_Frontend.Components.Pages;

public partial class ViewGames
{
    private string _serviceEndpoint;
    private List<GameDTO> _gameDTOs;
    private bool _isLoading = true;

    HttpClient _httpClient;

    protected override async Task OnInitializedAsync() => await Initialize();

    private async Task Initialize()
    {
        _serviceEndpoint = BaseUrlProvider.GetApiBaseUrl(Configuration);

		_httpClient = new HttpClient();
		_httpClient.BaseAddress = new Uri(_serviceEndpoint);

		_gameDTOs = await _httpClient.GetFromJsonAsync<List<GameDTO>>($"{_serviceEndpoint}/Game/GetAllGames");

		foreach (var item in _gameDTOs)
		{
			item.Base64bitStringPicture = $"data:image/jpeg;base64,{Convert.ToBase64String(item.Picture)}";
		}

		_isLoading = false;
        StateHasChanged();
    }
}

