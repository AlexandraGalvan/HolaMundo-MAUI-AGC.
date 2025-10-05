# HolaMundo - Validación de Contraseñas.

Proyecto desarrollado por **Alexandra Galván Chávez** para la materia de **Ciberinfraestructura de María Inés Calderón Zetter**.

## 📝 Descripción:
Esta aplicación valida contraseñas según los siguientes criterios:
- Al menos una **letra mayúscula**.
- Al menos una **letra minúscula**.
- Al menos un **número**.
- Al menos un **símbolo**.

Incluye:
- Mensajes de error o éxito en tiempo real mientras escribes la primera contraseña.
- Función de mostrar y ocultar la contraseña con el emoticón 👁️.
- Validación final al presionar el botón "¡VALIDAR LAS CONTRASEÑAS!".

## 🎯 Funcionalidad:
- Escenario inválido: Cuando la contraseña no cumple los requisitos o las contraseñas no coinciden.
- Escenario válido: Cuando la contraseña cumple los requisitos y ambas coinciden.

## 💻 Uso para macOS:
1. Abre el proyecto en **Visual Studio con .NET MAUI**.
2. Corre la aplicación en **Mac Catalyst**.
3. Ingresa una contraseña y repítela para validar.
4. Observa los mensajes de error o éxito según corresponda.
   
## 📂 Archivos incluidos (los más importantes):
- `MainPage.xaml` — Interfaz principal.
- `MainPage.xaml.cs` — Lógica de validación.
- `App.xaml` y `AppShell.xaml` — Configuración de la app.
- `Resources/` — Colores y estilos.
