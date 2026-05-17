using System.Globalization;

namespace ControllerFix_App.Services;

public static class AppLocalizer
{
    public const string Polish = "pl";
    public const string English = "en";

    private static readonly IReadOnlyDictionary<string, string> Pl = new Dictionary<string, string>
    {
        ["Language.Label"] = "Jezyk",
        ["Nav.Tester"] = "Tester",
        ["Nav.Deadzone"] = "Deadzone",
        ["Nav.GlobalFix"] = "Globalny Fix",
        ["Nav.Vibration"] = "Wibracje",
        ["Nav.Profiles"] = "Profile",

        ["Common.Ready"] = "Gotowy",
        ["Common.Scanning"] = "Skanowanie",
        ["Common.Test"] = "Test",
        ["Common.Refresh"] = "Odswiez",
        ["Common.Reset"] = "Reset",

        ["Input.NoXInput"] = "brak pada XInput",
        ["Input.XInputCount"] = "XInput: {0} pad",

        ["Tester.Title"] = "Tester pada",
        ["Tester.Input"] = "Wejscie",
        ["Tester.ActiveProfile"] = "Aktywny profil",
        ["Tester.SimpleVibration"] = "Prosty test wibracji",
        ["Tester.Connected"] = "Polaczony | pakiet {0} | {1}",
        ["Tester.Disconnected"] = "Brak pada | {0}",
        ["Tester.ButtonsNone"] = "Przyciski: -",
        ["Tester.Buttons"] = "Przyciski: {0}",
        ["Tester.Triggers"] = "LT {0:P0} | RT {1:P0}",
        ["Tester.RawSticks"] = "Raw L {0} | R {1}",
        ["Tester.FilteredSticks"] = "Po filtrze L {0} | R {1}",
        ["Tester.DeadzoneSummary"] = "L {0:P0}/{1:P0}/reset {2:P0} | R {3:P0}/{4:P0}/reset {5:P0}",
        ["Tester.VibrationTesting"] = "Test XInput...",
        ["Tester.VibrationOk"] = "Wibracja OK",
        ["Tester.VibrationNoXInput"] = "Brak wibracji przez XInput",

        ["Deadzone.Title"] = "Deadzone",
        ["Deadzone.LeftStick"] = "Lewy stick",
        ["Deadzone.RightStick"] = "Prawy stick",
        ["Deadzone.CenterLock"] = "Blokada centrum",
        ["Deadzone.Radial"] = "Radial",
        ["Deadzone.AutoCalibration"] = "Auto-kalibracja",
        ["Deadzone.Preview"] = "Podglad raw / filtered",
        ["Deadzone.Left"] = "Lewy",
        ["Deadzone.Right"] = "Prawy",
        ["Deadzone.Calibrating"] = "Kalibracja 3 s",
        ["Deadzone.Calibrated"] = "Ustawiono L {0:P0}/{1:P0}, R {2:P0}/{3:P0}",
        ["Deadzone.Inner"] = "Inner: {0:P0}",
        ["Deadzone.Outer"] = "Outer: {0:P0}",
        ["Deadzone.LeftReset"] = "Reset lewy: {0:P0}",
        ["Deadzone.RightReset"] = "Reset prawy: {0:P0}",

        ["Global.Title"] = "Globalny Fix",
        ["Global.XInputController"] = "Pad XInput",
        ["Global.HidHideDevice"] = "Urzadzenie HidHide",
        ["Global.Active"] = "Aktywny",
        ["Global.Off"] = "Globalny fix wylaczony",
        ["Global.InstallDrivers"] = "Zainstaluj sterowniki",
        ["Global.Session"] = "Sesja",
        ["Global.Emergency"] = "Awaryjnie: View + Menu + Y przez 2 s",
        ["Global.NoController"] = "Brak wykrytego pada",
        ["Global.ControllerCount"] = "Wykryto {0} pad",
        ["Global.DriverStatus"] = "ViGEm: {0} | HidHide: {1}",
        ["Global.Profile"] = "Profil: {0}",
        ["Global.Hidden"] = "Ukrywany: {0}",
        ["Global.HiddenNone"] = "Ukrywany: brak wybranego urzadzenia",
        ["Global.DriversNotReadyRestart"] = "Sterowniki nadal nie sa gotowe. Sprobuj ponownie po restarcie Windows.",
        ["Global.DriversReady"] = "Sterowniki gotowe",
        ["Global.InstallFinishedRestart"] = "Instalacja zakonczona, ale sterowniki nie sa jeszcze gotowe. Mozliwy wymagany restart Windows.",

        ["Vibration.Title"] = "Wibracje",
        ["Vibration.LeftMotor"] = "Lewy silnik",
        ["Vibration.RightMotor"] = "Prawy silnik",
        ["Vibration.LeftTrigger"] = "Lewy trigger impulse",
        ["Vibration.RightTrigger"] = "Prawy trigger impulse",
        ["Vibration.PresetPulse"] = "Preset: puls",
        ["Vibration.PresetSweep"] = "Preset: sweep",
        ["Vibration.Testing"] = "Test XInput/WGI",
        ["Vibration.NoSupport"] = "Brak obslugi XInput/WGI",

        ["Profiles.Title"] = "Profile",
        ["Profiles.Active"] = "Aktywny profil",
        ["Profiles.Name"] = "Nazwa",
        ["Profiles.DefaultName"] = "Moj profil",
        ["Profiles.NewFromCurrent"] = "Nowy z aktualnych",
        ["Profiles.Values"] = "Wartosci",
        ["Profiles.GeneratedName"] = "Profil {0}",
        ["Profiles.DefaultProfile"] = "Domyslny",
        ["Profiles.LightDrift"] = "Lekki drift",
        ["Profiles.StrongDrift"] = "Mocny drift",
        ["Profiles.Details"] = "{0}\nL inner {1:P0}, outer {2:P0}, reset {3:P0}\nR inner {4:P0}, outer {5:P0}, reset {6:P0}\nCentrum: {7}\nTryb: {8}",
        ["Profiles.CenterLocked"] = "blokada",
        ["Profiles.CenterOff"] = "wylaczone"
    };

    private static readonly IReadOnlyDictionary<string, string> En = new Dictionary<string, string>
    {
        ["Language.Label"] = "Language",
        ["Nav.Tester"] = "Tester",
        ["Nav.Deadzone"] = "Deadzone",
        ["Nav.GlobalFix"] = "Global Fix",
        ["Nav.Vibration"] = "Vibration",
        ["Nav.Profiles"] = "Profiles",

        ["Common.Ready"] = "Ready",
        ["Common.Scanning"] = "Scanning",
        ["Common.Test"] = "Test",
        ["Common.Refresh"] = "Refresh",
        ["Common.Reset"] = "Reset",

        ["Input.NoXInput"] = "no XInput controller",
        ["Input.XInputCount"] = "XInput: {0} controller",

        ["Tester.Title"] = "Controller tester",
        ["Tester.Input"] = "Input",
        ["Tester.ActiveProfile"] = "Active profile",
        ["Tester.SimpleVibration"] = "Simple vibration test",
        ["Tester.Connected"] = "Connected | packet {0} | {1}",
        ["Tester.Disconnected"] = "No controller | {0}",
        ["Tester.ButtonsNone"] = "Buttons: -",
        ["Tester.Buttons"] = "Buttons: {0}",
        ["Tester.Triggers"] = "LT {0:P0} | RT {1:P0}",
        ["Tester.RawSticks"] = "Raw L {0} | R {1}",
        ["Tester.FilteredSticks"] = "Filtered L {0} | R {1}",
        ["Tester.DeadzoneSummary"] = "L {0:P0}/{1:P0}/reset {2:P0} | R {3:P0}/{4:P0}/reset {5:P0}",
        ["Tester.VibrationTesting"] = "Testing XInput...",
        ["Tester.VibrationOk"] = "Vibration OK",
        ["Tester.VibrationNoXInput"] = "No vibration through XInput",

        ["Deadzone.Title"] = "Deadzone",
        ["Deadzone.LeftStick"] = "Left stick",
        ["Deadzone.RightStick"] = "Right stick",
        ["Deadzone.CenterLock"] = "Center lock",
        ["Deadzone.Radial"] = "Radial",
        ["Deadzone.AutoCalibration"] = "Auto-calibration",
        ["Deadzone.Preview"] = "Raw / filtered preview",
        ["Deadzone.Left"] = "Left",
        ["Deadzone.Right"] = "Right",
        ["Deadzone.Calibrating"] = "Calibrating 3 s",
        ["Deadzone.Calibrated"] = "Set L {0:P0}/{1:P0}, R {2:P0}/{3:P0}",
        ["Deadzone.Inner"] = "Inner: {0:P0}",
        ["Deadzone.Outer"] = "Outer: {0:P0}",
        ["Deadzone.LeftReset"] = "Left reset: {0:P0}",
        ["Deadzone.RightReset"] = "Right reset: {0:P0}",

        ["Global.Title"] = "Global Fix",
        ["Global.XInputController"] = "XInput controller",
        ["Global.HidHideDevice"] = "HidHide device",
        ["Global.Active"] = "Active",
        ["Global.Off"] = "Global fix off",
        ["Global.InstallDrivers"] = "Install drivers",
        ["Global.Session"] = "Session",
        ["Global.Emergency"] = "Emergency: hold View + Menu + Y for 2 s",
        ["Global.NoController"] = "No controller detected",
        ["Global.ControllerCount"] = "Detected {0} controller",
        ["Global.DriverStatus"] = "ViGEm: {0} | HidHide: {1}",
        ["Global.Profile"] = "Profile: {0}",
        ["Global.Hidden"] = "Hidden: {0}",
        ["Global.HiddenNone"] = "Hidden: no selected device",
        ["Global.DriversNotReadyRestart"] = "Drivers are still not ready. Try again after restarting Windows.",
        ["Global.DriversReady"] = "Drivers ready",
        ["Global.InstallFinishedRestart"] = "Installation finished, but the drivers are not ready yet. Windows may need a restart.",

        ["Vibration.Title"] = "Vibration",
        ["Vibration.LeftMotor"] = "Left motor",
        ["Vibration.RightMotor"] = "Right motor",
        ["Vibration.LeftTrigger"] = "Left trigger impulse",
        ["Vibration.RightTrigger"] = "Right trigger impulse",
        ["Vibration.PresetPulse"] = "Preset: pulse",
        ["Vibration.PresetSweep"] = "Preset: sweep",
        ["Vibration.Testing"] = "Testing XInput/WGI",
        ["Vibration.NoSupport"] = "No XInput/WGI support",

        ["Profiles.Title"] = "Profiles",
        ["Profiles.Active"] = "Active profile",
        ["Profiles.Name"] = "Name",
        ["Profiles.DefaultName"] = "My profile",
        ["Profiles.NewFromCurrent"] = "New from current",
        ["Profiles.Values"] = "Values",
        ["Profiles.GeneratedName"] = "Profile {0}",
        ["Profiles.DefaultProfile"] = "Default",
        ["Profiles.LightDrift"] = "Light drift",
        ["Profiles.StrongDrift"] = "Strong drift",
        ["Profiles.Details"] = "{0}\nL inner {1:P0}, outer {2:P0}, reset {3:P0}\nR inner {4:P0}, outer {5:P0}, reset {6:P0}\nCenter: {7}\nMode: {8}",
        ["Profiles.CenterLocked"] = "locked",
        ["Profiles.CenterOff"] = "off"
    };

    public static string DetectSystemLanguage()
    {
        return CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.Equals(Polish, StringComparison.OrdinalIgnoreCase)
            ? Polish
            : English;
    }

    public static string NormalizeLanguage(string? language)
    {
        return language?.Equals(Polish, StringComparison.OrdinalIgnoreCase) == true ? Polish : English;
    }

    public static string Get(string language, string key)
    {
        IReadOnlyDictionary<string, string> table = NormalizeLanguage(language) == Polish ? Pl : En;
        return table.TryGetValue(key, out string? value) ? value : key;
    }

    public static string Format(string language, string key, params object?[] args)
    {
        return string.Format(CultureInfo.CurrentCulture, Get(language, key), args);
    }

    public static string LocalizeProfileName(string language, string profileId, string storedName)
    {
        return profileId switch
        {
            "default" => Get(language, "Profiles.DefaultProfile"),
            "drift-light" => Get(language, "Profiles.LightDrift"),
            "drift-strong" => Get(language, "Profiles.StrongDrift"),
            _ => storedName
        };
    }

    public static string LocalizeStatusMessage(string language, string message)
    {
        if (NormalizeLanguage(language) == Polish)
        {
            return message;
        }

        return message switch
        {
            "Globalny fix wylaczony" => "Global fix off",
            "Globalny fix aktywny" => "Global fix active",
            "Pad odlaczony - wirtualny pad jest neutralny" => "Controller disconnected - virtual controller is neutral",
            "Odswiezam status sterownikow" => "Refreshing driver status",
            "ViGEmBus gotowy" => "ViGEmBus ready",
            "ViGEmBus nie jest zainstalowany" => "ViGEmBus is not installed",
            "ViGEmBus jest zainstalowany, ale brak dostepu do sterownika" => "ViGEmBus is installed, but the driver is not accessible",
            _ when message.StartsWith("ViGEmBus niedostepny: ", StringComparison.OrdinalIgnoreCase) =>
                "ViGEmBus unavailable: " + message["ViGEmBus niedostepny: ".Length..],
            _ when message.StartsWith("Szukam najnowszego instalatora ", StringComparison.OrdinalIgnoreCase) =>
                "Searching for the latest " + message["Szukam najnowszego instalatora ".Length..] + " installer",
            _ when message.StartsWith("Pobieram ", StringComparison.OrdinalIgnoreCase) =>
                "Downloading " + message["Pobieram ".Length..],
            _ when message.StartsWith("Instaluje ", StringComparison.OrdinalIgnoreCase)
                && message.EndsWith(" w trybie cichym", StringComparison.OrdinalIgnoreCase) =>
                "Installing " + message["Instaluje ".Length..^" w trybie cichym".Length] + " silently",
            _ when message.Contains(": tryb cichy zwrocil kod ", StringComparison.OrdinalIgnoreCase) =>
                message.Replace(": tryb cichy zwrocil kod ", ": silent mode returned code ", StringComparison.OrdinalIgnoreCase)
                    .Replace(", uruchamiam kreator", ", starting setup wizard", StringComparison.OrdinalIgnoreCase),
            _ when message.EndsWith(": instalator zakonczyl prace", StringComparison.OrdinalIgnoreCase) =>
                message[..^": instalator zakonczyl prace".Length] + ": installer finished",
            _ => message
        };
    }
}
