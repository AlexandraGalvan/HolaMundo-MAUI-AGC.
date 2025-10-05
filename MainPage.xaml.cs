using System.Text.RegularExpressions;
namespace HolaMundo;

/*
La contraseña deberá exigir:
- Al menos una letra mayúscula.
- Al menos una letra minúscula.
- Al menos un símbolo.
- Al menos un número.
*/
		
public partial class MainPage : ContentPage
{
	bool isPasswordHidden = true; // Variable para controlar si las contraseñas se ocultan o se muestran.

	public MainPage()
	{
		InitializeComponent();
	}

	// Detectar si la primera contraseña cumple con los requisitos antes de escribir de nuevo la contraseña.
	// Este es un evento que se ejecuta cada vez que cambia el texto del primer campo de la contraseña.
	private void OnPassword1Changed(object sender, TextChangedEventArgs e)
	{
		string pattern = @"^(?=.*[A-Z])(?=.*[a-z])(?=.*\d)(?=.*[^a-zA-Z0-9]).+$"; // Expresión regular para validar los requisitos.
		string password = Password1.Text ?? "";

		if (string.IsNullOrEmpty(password)) // Si está vacío, entonces se oculta el mensaje.
		{
			PasswordErrorLabel.IsVisible = false;
			return;
		}

		if (!Regex.IsMatch(password, pattern)) // Si no cumple las condiciones, se muestra el mensaje en rojo.
		{
			PasswordErrorLabel.Text = "❌ La contraseña debe tener al menos una mayúscula, una minúscula, un número y un símbolo.";
			PasswordErrorLabel.IsVisible = true;
		}
		else // Si cumple las condiciones, se muestra el mensaje en verde.
		{
			PasswordErrorLabel.Text = "✅ La contraseña cumple con los requisitos.";
			PasswordErrorLabel.TextColor = Colors.Green;
			PasswordErrorLabel.IsVisible = true;
		}
	}

	// Para alternar la visibilidad de las contraseñas.
	private void OnTogglePasswordClicked(object sender, EventArgs e)
	{
		isPasswordHidden = !isPasswordHidden;
		Password1.IsPassword = isPasswordHidden;
		Password2.IsPassword = isPasswordHidden;
	}

	// Validar que ambas contraseñas sean iguales al hacer clic.
	private async void OnValidateClicked(object sender, EventArgs e)
	{
		string password1 = Password1.Text ?? ""; // Almacenar la primera contraseña.
		string password2 = Password2.Text ?? ""; // Almacenar la segunda contraseña.

		string pattern = @"^(?=.*[A-Z])(?=.*[a-z])(?=.*\d)(?=.*[^a-zA-Z0-9]).+$"; // Misma expresión regular usada en la validación automática.

		if (!Regex.IsMatch(password1, pattern)) // Se valida la estructura de la contraseña.
		{
			await DisplayAlert("¡Error!", "❌ Las contraseñas no cumplen con los requisitos.", "¡OK!");
			return;
		}

		if (password1 != password2) // Se valida coincidencia entre ambas contraseñas.
		{
			await DisplayAlert("¡Error!", "❌ Las contraseñas no coinciden.", "¡OK!");
			return;
		} 

		// Si todo funciona correctamente.
		await DisplayAlert("¡Éxito!", "✅ Las contraseñas han sido validadas correctamente.", "¡OK!");
	}
}