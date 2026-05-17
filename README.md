# ControllerFix

WinUI 3 tester padow Xbox z wizualizatorem, kalibracja deadzone i globalnym trybem korekcji stick driftu przez ViGEm + HidHide.

## Uruchomienie

```powershell
dotnet build ControllerFix.sln
dotnet run --project src\ControllerFix.App\ControllerFix.App.csproj
```

## Globalny Fix

Tryb globalny wymaga sterownikow:

- ViGEmBus dla wirtualnego kontrolera Xbox 360.
- HidHide dla ukrycia fizycznego pada przed grami.

Aplikacja potrafi zainstalowac je automatycznie z GitHub releases. Po kliknieciu `Zainstaluj sterowniki` albo wlaczeniu `Globalny Fix` pobiera najnowszy pasujacy asset release:

- `ViGEm/ViGEmBus`
- `nefarius/HidHide`

Instalatory sa uruchamiane przez UAC, wiec Windows moze poprosic o zgode administratora. Po instalacji aplikacja odswieza status sterownikow. Jesli instalator wymaga restartu, globalny fix bedzie gotowy po restarcie Windows.

Po wlaczeniu globalnego fixu aplikacja tworzy wirtualnego pada, dodaje biezacy proces do whitelist HidHide, dodaje wybrane urzadzenie do listy ukrywanych i przy wylaczeniu usuwa tylko wpisy dodane w tej sesji.

## Asset

Wizualizator pada korzysta z `Xbox_Controller.svg` z Wikimedia Commons, CC0, autor Jishenaz:
https://commons.wikimedia.org/wiki/File:Xbox_Controller.svg
