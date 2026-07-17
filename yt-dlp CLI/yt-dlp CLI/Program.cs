using System;
using System.Diagnostics;
using System.IO;
using System.Threading;

namespace YTDLP_Downloader
{
    internal class Program
    {
        static string User =
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

        static string YtDlp =
            Path.Combine(User, "Tools", "yt-dlp", "yt-dlp.exe");

        static string Ffmpeg =
            Path.Combine(User, "Tools", "ffmpeg", "bin");

        static string Output =
            Path.Combine(User, "Videos", "yt-dlp");


        static void Main(string[] args)
        {
            Console.Title = "YT-DLP Downloader - by Bentendo | visit github.com/BentendoYT for more";
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Clear();
            Console.CursorVisible = false;

            Directory.CreateDirectory(Output);

            CheckDependencies();

            Thread.Sleep(1000);
            Console.Clear();

            while (true)
            {
                Console.Clear();
                Banner();

                Console.Write("\nYouTube URL: ");

                Console.CursorVisible = true;
                string url = Console.ReadLine();
                Console.CursorVisible = false;

                if (string.IsNullOrWhiteSpace(url))
                    continue;

                string type = SelectFormat();

                if (type == "exit")
                {
                    Environment.Exit(0);
                }

                Download(url, type);
            }
        }


        static void Banner()
        {
            string[] lines =
            {
                @"██╗   ██╗████████╗   ██████╗ ██╗     ██████╗      ██████╗██╗     ██╗",
                @"╚██╗ ██╔╝╚══██╔══╝   ██╔══██╗██║     ██╔══██╗    ██╔════╝██║     ██║",
                @" ╚████╔╝    ██║█████╗██║  ██║██║     ██████╔╝    ██║     ██║     ██║",
                @"  ╚██╔╝     ██║╚════╝██║  ██║██║     ██╔═══╝     ██║     ██║     ██║",
                @"   ██║      ██║      ██████╔╝███████╗██║         ╚██████╗███████╗██║",
                @"   ╚═╝      ╚═╝      ╚═════╝ ╚══════╝╚═╝          ╚═════╝╚══════╝╚═╝",
                @"",
                @"          ***YT-DLP Downloader - by Bentendo | visit github.com/BentendoYT for more***"
            };

            int total = lines.Length;

            for (int i = 0; i < total; i++)
            {
                double t = (double)i / (total - 1);

                int r = 0;
                int g = (int)(175 + (80 * t));
                int b = (int)(233 + (22 * t));

                Console.Write($"\x1b[38;2;{r};{g};{b}m");
                Console.WriteLine(lines[i]);
            }

            Console.Write("\x1b[0m");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine();
        }



        static void CheckDependencies()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;

            if (File.Exists(YtDlp))
                Console.WriteLine("[+] yt-dlp found");
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("[!] yt-dlp missing");
                Console.ForegroundColor = ConsoleColor.Cyan;
            }

            Thread.Sleep(500);

            if (File.Exists(Path.Combine(Ffmpeg, "ffmpeg.exe")))
                Console.WriteLine("[+] FFmpeg found");
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("[!] FFmpeg missing");
                Console.ForegroundColor = ConsoleColor.Cyan;
            }
        }



        static string SelectFormat()
        {
            string[] labels =
            {
                "Download MP4",
                "Download MP3",
                "Download WAV",
                "Best Quality",
                "Exit"
            };

            string[] values =
            {
                "video",
                "mp3",
                "wav",
                "best",
                "exit"
            };

            Console.CursorVisible = false;
            int selectedIndex = 0;

            while (true)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("Choose Format (Use UP/DOWN arrows, ENTER to select)");
                Console.WriteLine("====================================================");
                Console.WriteLine();

                for (int i = 0; i < labels.Length; i++)
                {
                    string displayText = (i + 1) + ". " + labels[i];

                    if (i == selectedIndex)
                    {
                        Console.BackgroundColor = ConsoleColor.White;
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine(displayText);
                        Console.BackgroundColor = ConsoleColor.Black;
                        Console.ForegroundColor = ConsoleColor.Cyan;
                    }
                    else
                    {
                        Console.WriteLine(displayText);
                    }
                }

                ConsoleKeyInfo input = Console.ReadKey(true);

                if (input.Key == ConsoleKey.UpArrow)
                {
                    selectedIndex = (selectedIndex - 1 + labels.Length) % labels.Length;
                }
                else if (input.Key == ConsoleKey.DownArrow)
                {
                    selectedIndex = (selectedIndex + 1) % labels.Length;
                }
                else if (input.Key == ConsoleKey.Enter)
                {
                    return values[selectedIndex];
                }
            }
        }



        static void Download(string url, string type)
        {
            Console.Clear();
            Banner();

            string args = "";


            if (type == "video")
            {
                args =
                $"--ffmpeg-location \"{Ffmpeg}\" " +
                $"-f bestvideo+bestaudio " +
                $"-o \"{Output}\\%(title)s.%(ext)s\" " +
                $"\"{url}\"";
            }


            if (type == "mp3")
            {
                args =
                $"--ffmpeg-location \"{Ffmpeg}\" " +
                $"-x --audio-format mp3 " +
                $"-o \"{Output}\\%(title)s.%(ext)s\" " +
                $"\"{url}\"";
            }


            if (type == "wav")
            {
                args =
                $"--ffmpeg-location \"{Ffmpeg}\" " +
                $"-x --audio-format wav " +
                $"-o \"{Output}\\%(title)s.%(ext)s\" " +
                $"\"{url}\"";
            }


            if (type == "best")
            {
                args =
                $"--ffmpeg-location \"{Ffmpeg}\" " +
                $"-o \"{Output}\\%(title)s.%(ext)s\" " +
                $"\"{url}\"";
            }


            Run(args);

            Console.Clear();
            Banner();

            Console.WriteLine("Finished. Press ENTER...");
            Console.ReadLine();
        }



        static void Run(string arguments)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;

            ProcessStartInfo psi = new ProcessStartInfo()
            {
                FileName = YtDlp,
                Arguments = arguments,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };


            using (Process p = Process.Start(psi))
            {
                while (!p.StandardOutput.EndOfStream)
                {
                    Console.WriteLine(p.StandardOutput.ReadLine());
                }

                p.WaitForExit();
            }
        }
    }
}