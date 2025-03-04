using GameApp_Frontend.Components.Common;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.Configuration;
using Models;

namespace GameApp_Frontend.Components.Pages;

public partial class EditGames
{
	private string _serviceEndpoint;
	private List<GameDTO> _gameDTOs;
	private bool _isLoading = true;
	private long _editingGame;
	private bool _isEditing = false;

	HttpClient _httpClient;

	private string _editingPicture;
	private string _editingName;
	private string _editingDescription;
	private int _editingRating;

	protected override async Task OnInitializedAsync() => await Initialize();

	private async Task Initialize()
	{
		_serviceEndpoint = BaseUrlProvider.GetApiBaseUrl(Configuration);

		_httpClient = new HttpClient();
		_httpClient.BaseAddress = new Uri(_serviceEndpoint);

		await GetData();

        _isLoading = false;
		StateHasChanged();
	}

	private async Task GetData()
	{
        _gameDTOs = await _httpClient.GetFromJsonAsync<List<GameDTO>>($"{_serviceEndpoint}/Game/GetAllGames");

        foreach (var item in _gameDTOs)
        {
            item.Base64bitStringPicture = $"data:image/jpeg;base64,{Convert.ToBase64String(item.Picture)}";
        }
    }

	private async Task UploadPicture(InputFileChangeEventArgs e)
	{
		var file = e.File;
		if (file == null || file.ContentType != "image/jpeg")
		{
			_editingPicture = string.Empty;
			Console.WriteLine("Invalid file type or file is null.");
			return;
		}
		try
		{
			using var stream = file.OpenReadStream(maxAllowedSize: 15 * 1024 * 1024); // Allow files up to 15MB
			using var ms = new MemoryStream();

			await stream.CopyToAsync(ms); // Efficiently copy to MemoryStream

			_editingPicture = $"data:image/jpeg;base64,{Convert.ToBase64String(ms.ToArray())}";
			Console.WriteLine("File uploaded successfully.");
		}
		catch (Exception ex)
		{
			Console.WriteLine($"File upload error: {ex.Message}");
			_editingPicture = string.Empty;
		}

		await InvokeAsync(StateHasChanged); // Ensure UI updates
	}

	private void ChangeEditingGame()
	{
		_editingPicture = _gameDTOs.First(x => x.Id == _editingGame).Base64bitStringPicture;
        _editingName = _gameDTOs.First(x => x.Id == _editingGame).Name;
        _editingDescription = _gameDTOs.First(x => x.Id == _editingGame).Description;
        _editingRating = _gameDTOs.First(x => x.Id == _editingGame).Rating;
    }

	private async Task AddGame()
	{
		if (!_gameDTOs.Any(x => x.Id == 0))
		{
            _gameDTOs.Add(new GameDTO());
        }

		_isEditing = true;
		_editingGame = 0;
		ChangeEditingGame();

        StateHasChanged();
	}

	private async Task SaveGame()
	{
		_isLoading = true;

		if (_editingGame == 0)
		{
			GameDTO gameDTO = new GameDTO()
			{
				Name = _editingName,
				Description = _editingDescription,
				Rating = _editingRating,
				Picture = Convert.FromBase64String(_editingPicture.Replace("data:image/jpeg;base64,", ""))
			};

			var result = await _httpClient.PostAsJsonAsync($"{_serviceEndpoint}/Game/AddGame", gameDTO);
		}
		else
		{
			GameDTO gameToEdit = _gameDTOs.Single(x => x.Id == _editingGame);

			gameToEdit.Name = _editingName;
			gameToEdit.Description = _editingDescription;
			gameToEdit.Rating = _editingRating;
			gameToEdit.Picture = Convert.FromBase64String(_editingPicture.Replace("data:image/jpeg;base64,", ""));

			await _httpClient.PutAsJsonAsync($"{_serviceEndpoint}/Game/EditGameById/{_editingGame}", gameToEdit);
		}

		_isEditing = false;
		await GetData();

		_isLoading = false;
	}

	private void CancelEditing()
	{
		_isEditing = false;

		if(_editingGame == 0 && _gameDTOs.FirstOrDefault(x => x.Id == 0) != null)
		{
			_gameDTOs.Remove(_gameDTOs.Single(x => x.Id == 0));
		}

		StateHasChanged();
	}

	private void EditGame(long id)
	{
		CancelEditing();

		_editingGame = id;
		ChangeEditingGame();
		_isEditing = true; 

		StateHasChanged(); 
	}

	private async void DeleteGame(long id)
	{
		_isLoading = true;
		StateHasChanged();

		await _httpClient.DeleteAsync($"{_serviceEndpoint}/Game/RemoveGameById/{id}");

		await GetData();

		_isLoading = false;
		StateHasChanged();
	}
}
