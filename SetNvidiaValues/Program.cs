using NvAPIWrapper;
using NvAPIWrapper.Display;
using System;
using System.IO;
using System.Text.Json;


namespace VibranceToggle
{
    internal class Program
    {
        static void Main(string[] args)
        {
            NVIDIA.Initialize();
            Display[] displays = Display.GetDisplays();

            if (displays.Length == 0)
            {
                return;
            }

            int Displaynumber = 0;
            int currentVibrance = displays[Displaynumber].DigitalVibranceControl.CurrentLevel;
            //int currentHue = displays[Displaynumber].HUEControl.CurrentAngle;

            if (args.Length == 0)
            {
                Config? loadedConfiguration = LoadConfiguration();
                if (loadedConfiguration == null) {
                    //Console.WriteLine("config not found. use -v or -h to configure.");
                    Console.WriteLine("config not found. use -v to configure.");
                    return;
                }
                Displaynumber = loadedConfiguration.DisplayNumber;

                if (Displaynumber < 0 || Displaynumber >= displays.Length)
                {
                    Console.WriteLine("Configured display not found.");
                    return;
                }

                currentVibrance = displays[Displaynumber].DigitalVibranceControl.CurrentLevel;
                if (currentVibrance == loadedConfiguration.FirstVibrance)
                {
                    displays[Displaynumber].DigitalVibranceControl.CurrentLevel = loadedConfiguration.SecondVibrance;
                }
                else
                {
                    displays[Displaynumber].DigitalVibranceControl.CurrentLevel = loadedConfiguration.FirstVibrance;
                }

            }
            else
            {
                switch (args[0])
                {
                    case "-v":
                        Console.WriteLine("Digital vibrance switch shortcut setup");
                        Console.WriteLine("Select which display (0 - {0}) will be affected (default 0)", displays.Length - 1);

                        string? vibranceInput = Console.ReadLine();

                        if (int.TryParse(vibranceInput, out int selectedDisplay) &&
                            selectedDisplay >= 0 && selectedDisplay < displays.Length)
                        {
                            Displaynumber = selectedDisplay;
                            currentVibrance = displays[Displaynumber].DigitalVibranceControl.CurrentLevel;
                        }

                       int vibrance = EnterVibrance(displays, Displaynumber, currentVibrance);
                       Config configuration = new Config();
                        configuration.DisplayNumber = Displaynumber;
                        configuration.FirstVibrance = currentVibrance;
                        configuration.SecondVibrance = vibrance;
                        SaveConfiguration(configuration);
                        break;
                        //HUE coming in the next version
                    //case "-h":
                    //    Console.WriteLine("Hue switch shortcut setup");
                    //    Console.WriteLine("Select which display (0 - {0}) will be affected (default 0)", displays.Length - 1);

                    //    string? hueInput = Console.ReadLine();

                    //    if (int.TryParse(hueInput, out int selectedHueDisplay) && selectedHueDisplay >= 0 && selectedHueDisplay < displays.Length)
                    //    {
                    //        Displaynumber = selectedHueDisplay;
                    //        currentHue = displays[Displaynumber].HUEControl.CurrentAngle;
                    //    }
                    //    break;

                    default:
                        Console.WriteLine("not a valid argument");
                        break;
                }
            }
        }

        static int EnterVibrance(Display[] displays, int Displaynumber, int currentVibrance)
        {
            Console.WriteLine("Current (first) digital vibrance value: {0} ", currentVibrance);
            Console.WriteLine("enter second digital vibrance value (0 - 100):");

            if (int.TryParse(Console.ReadLine(), out int enteredValue) && enteredValue <= 100 && enteredValue >= 0)
            {
                return enteredValue;
            }

            return currentVibrance;
        }
        static void SaveConfiguration(Config configuration)
        {
            string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "VibranceToggle");

            Directory.CreateDirectory(folder);

            string path = Path.Combine(folder, "config.json");

            string contents = JsonSerializer.Serialize(configuration);

            File.WriteAllText(path, contents);
        }
        static Config? LoadConfiguration()
        {
            string folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "VibranceToggle");

            string path = Path.Combine(folder, "config.json");

            if (File.Exists(path) == false)
            {
                return null;
            }

            string contents = File.ReadAllText(path);

            return JsonSerializer.Deserialize<Config>(contents);
        }
    }
}

