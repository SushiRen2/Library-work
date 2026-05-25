using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace modified_playlist
{
    
        internal class Program
        {
            static List<string> playlist = new List<string>();

            static Random random = new Random();

            static void Main(string[] args)
            {
                bool running = true;

                while (running)
                {
                    Console.WriteLine("\n== MUSIC PLAYLIST MENU ==");
                    Console.WriteLine("1. Add Songs");
                    Console.WriteLine("2. Display Playlist");
                    Console.WriteLine("3. Search Songs");
                    Console.WriteLine("4. Shuffle Playlist");
                    Console.WriteLine("5. Remove Song");
                    Console.WriteLine("6. Reverse Playlist");
                    Console.WriteLine("7. Exit");
                    Console.Write("Choose an option: ");

                    try
                    {
                        int choice = int.Parse(Console.ReadLine());

                        switch (choice)
                        {
                            case 1: AddSongs(); break;
                            case 2: DisplayPlaylist(); break;
                            case 3: SearchSongs(); break;
                            case 4: ShufflePlaylist(); break;
                            case 5: RemoveSong(); break;
                            case 6: ReversePlaylist(); break;
                            case 7: running = false; break;
                            default: Console.WriteLine("Invalid option."); break;
                        }
                    }
                    catch (Exception)
                    {
                        Console.WriteLine("Invalid input. Please enter a number.");
                    }
                }
              
            }


        static void AddSongs()
        {
            try
            {
                Console.WriteLine("Enter song names (type 'done' to stop):");

                while (true)
                {
                    string song = Console.ReadLine();

                    if (song.ToLower() == "done")
                        break;

                    
                    if (playlist.Contains(song)) // can now prevent duplication
                    {
                        Console.WriteLine("Song already exists in the playlist.");
                    }
                    else
                    {
                        playlist.Add(song);
                        Console.WriteLine("Song added.");
                    }
                }
            }
            catch (Exception)
            {
                Console.WriteLine("Error adding songs.");
            }
            
        }



        static void DisplayPlaylist()
        {
            try
            {
                if (playlist.Count == 0)
                {
                    Console.WriteLine("Playlist is empty.");
                    Console.Clear();
                    return;
                }
                
                Console.WriteLine("\n--- Current Playlist ---"); // List is updated to show number of song in list
                Console.WriteLine("Total Songs: " + playlist.Count); 

                for (int i = 0; i < playlist.Count; i++)
                {
                    Console.WriteLine((i + 1) + ". " + playlist[i]);
                }
            }
            catch (Exception)
            {
                Console.WriteLine("Error displaying playlist.");
            }
            
        }



        static void SearchSongs()
            {
                try
                {
                    Console.Write("Enter song name to search: ");
                    string search = Console.ReadLine().ToLower();
                    bool found = false;

                    foreach (string song in playlist)
                    {
                        if (song.ToLower().Contains(search))
                        {
                            Console.WriteLine("Found: " + song);
                            found = true;
                        }
                    }

                    if (!found)
                    {
                        Console.WriteLine("No matching songs found.");
                    }
                }
                catch (Exception)
                {
                    Console.WriteLine("Error searching songs.");
                }
            }


            static void ShufflePlaylist()
            {
                try
                {
                    if (playlist.Count < 2)
                    {
                        Console.WriteLine("Playlist cannot be shuffled (need at least 2 songs).");
                        return;
                    }

                    Console.Write("Do you want to shuffle the playlist? (yes/no): ");
                    string choice = Console.ReadLine().ToLower();

                    if (choice == "yes")
                    {
                        for (int i = 0; i < playlist.Count; i++)
                        {
                            int j = random.Next(playlist.Count);


                            string temp = playlist[i];
                            playlist[i] = playlist[j];
                            playlist[j] = temp;
                        }

                        Console.WriteLine("Playlist shuffled.");
                        DisplayPlaylist();
                    }
                }
                catch (Exception)
                {
                    Console.WriteLine("Error shuffling playlist.");
                }
            }


            static void RemoveSong()
            {
                try
                {
                    Console.Write("Do you want to remove a song? (yes/no): ");
                    string choice = Console.ReadLine().ToLower();

                    if (choice == "yes")
                    {
                        Console.Write("Enter song name to remove: ");
                        string songToRemove = Console.ReadLine();

                        if (playlist.Remove(songToRemove))
                        {
                            Console.WriteLine("Song removed successfully.");
                        }
                        else
                        {
                            Console.WriteLine("Song not found.");
                        }
                    }
                }
                catch (Exception)
                {
                    Console.WriteLine("Error removing song.");
                }
            }


            static void ReversePlaylist()
            {
                try
                {
                    if (playlist.Count < 2)
                    {
                        Console.WriteLine("Playlist cannot be reversed (need at least 2 songs).");
                        return;
                    }

                    Console.Write("Do you want to reverse the playlist? (yes/no): ");
                    string choice = Console.ReadLine().ToLower();

                    if (choice == "yes")
                    {
                        playlist.Reverse();
                        Console.WriteLine("Playlist reversed.");
                        DisplayPlaylist();
                    }
                }
                catch (Exception)
                {
                    Console.WriteLine("Error reversing playlist.");
                }
            }
        }
    }

