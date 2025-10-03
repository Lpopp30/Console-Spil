using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Spillet
{
    public class Quiz : Action
    {
        public string[] SvarMuligheder { get; set; }

        public int Hints { get; set; }

        public Quiz(int id, string description, string[] svarMuligheder, int hints) : base(id, description)
        {
            SvarMuligheder = svarMuligheder;
            Hints = hints;
        }


        public override void Execute()
        {
            for (int i = 0; i < SvarMuligheder.Length; i += 4)
            {
                
                bool QuizLoop = true;
                do
                {
                    Console.Clear();
                    Console.WriteLine("Her er dine spørgsmål. For at bruge et object. Skriv 9");
                    Console.WriteLine(SvarMuligheder[i + 2] + SvarMuligheder[i + 3]);
                    string BrugerSvar = Console.ReadLine().ToLower();
                    int.TryParse(BrugerSvar, out int BrugerSvarTal);

                    if (SvarMuligheder[i] == BrugerSvar)
                    {
                        Console.WriteLine("Det var rigtigt");
                        QuizLoop = false;
                        if (Id <= -1)
                        {
                            Id -= 1;
                        }
                    }
                    else if (BrugerSvarTal == 9)
                    {
                        Console.WriteLine("Hvilket object ville du bruge. Skriv venligst navnet på det object du ville bruge.");
                        foreach (Item Item in Inventory.Haves)
                        {
                            Console.WriteLine(Item.ItemName);
                        }
                        string ObjectValg = Console.ReadLine().ToLower();

                        switch (ObjectValg)
                        {
                            case "hints":
                                {
                                    Console.WriteLine($"Du har valgt objectet Hint. {ItemService.Hints.Description}");
                                    if (ItemService.Hints.UsesLeft > 0)
                                    {
                                        Console.Clear();
                                        int a = i + 1;
                                        Console.WriteLine(SvarMuligheder[a]);
                                        ItemService.Hints.UsesLeft -= 1;
                                        Console.WriteLine("Du har i alt: " + ItemService.Hints.UsesLeft + " Hints");
                                    }
                                    else
                                    {
                                        Console.WriteLine("Du har devsærre ikke nok hints. Goodluck");
                                    }
                                    break;
                                }
                            case "skjold":
                                {
                                    Console.WriteLine($"Du har valgt objectet skjold. {ItemService.Shield.Description}");
                                    if (ItemService.Shield.UsesLeft > 0)
                                    {
                                        Console.Clear();
                                        i += 4;
                                        ItemService.Shield.UsesLeft -= 1;
                                        Console.WriteLine("Du har i alt: " + ItemService.Shield.UsesLeft + " Skjold");
                                    }
                                    else
                                    {
                                        Console.WriteLine("Du har devsærre flere skjold tilbage. Goodluck");
                                    }
                                    break;
                                }
                            case "sæbe":
                                {
                                    Console.WriteLine($"Du har valgt objectet sæbe. {ItemService.Soap.Description}");
                                    if (ItemService.Soap.UsesLeft > 0)
                                    {
                                        Console.Clear();
                                        ItemService.Soap.UsesLeft -= 1;
                                        Console.WriteLine("Du har i alt: " + ItemService.Soap.UsesLeft + " sæbe");
                                    }
                                    else
                                    {
                                        Console.WriteLine("Du har devsærre ikke nok sæbe. Goodluck");
                                    }
                                    break;
                                }
                            case "gravity":
                                {
                                    Console.WriteLine($"Du har valgt objectet gravity. {ItemService.Gravitonium.Description}");
                                    if (ItemService.Gravitonium.UsesLeft > 0)
                                    {
                                        Console.Clear();
                                        ItemService.Gravitonium.UsesLeft -= 1;
                                        Console.WriteLine("Du har i alt: " + ItemService.Gravitonium.UsesLeft + " gravity");
                                    }
                                    else
                                    {
                                        Console.WriteLine("Du har devsærre ikke nok gravity. Goodluck");
                                    }
                                    break;
                                }
                            case "blåt sværd":
                                {
                                    Console.WriteLine($"Du har valgt objectet Blåt Sværd. {ItemService.BlueSword.Description}");
                                    if (ItemService.BlueSword.UsesLeft > 0)
                                    {
                                        Console.Clear();
                                        ItemService.BlueSword.UsesLeft -= 1;
                                        Console.WriteLine("Du har i alt: " + ItemService.BlueSword.UsesLeft + " Blåt Sværd");
                                    }
                                    else
                                    {
                                        Console.WriteLine("Du har devsærre ikke nok Blåt Sværd. Goodluck");
                                    }
                                    break;
                                }
                            case "jakkesæt":
                                {
                                    Console.WriteLine($"Du har valgt objectet jakkesæt. {ItemService.Suit.Description}");
                                    if (ItemService.Suit.UsesLeft > 0)
                                    {
                                        Console.Clear();
                                        ItemService.Suit.UsesLeft -= 1;
                                        Console.WriteLine("Du har i alt: " + ItemService.Suit.UsesLeft + " jakkesæt");
                                    }
                                    else
                                    {
                                        Console.WriteLine("Du har devsærre ikke nok jakkesæt. Goodluck");
                                    }
                                    break;
                                }
                            default:
                                {
                                    Console.WriteLine("Der er sket en fejl. Tryk enter og prøv venligst igen");
                                    break;
                                }
                        }
                        Console.ReadKey();
                    }
                    else if (BrugerSvar != SvarMuligheder[i] && BrugerSvarTal >= 1 && BrugerSvarTal <= 4)
                    {
                        Console.WriteLine("Det er forkert. Dum. Du mister 10 liv");
                        Players.Health -= 10;
                        Console.WriteLine($"Du har i alt {Players.Health} liv");
                        if (Id <= -1)
                        {
                            Id += 1;
                        }
                        if (Players.Health <= 0)
                        {
                            QuizLoop = false;
                            i = SvarMuligheder.Length;
                        }
                        Console.ReadKey();
                    }
                    else
                    {
                        Console.WriteLine("Der er sket en fejl. Tryk enter og prøv venligst igen");
                        Console.ReadKey();
                    }
                    
                }
                while (QuizLoop);
            }
            if (Players.Health <= 0)
            {
                Console.WriteLine("Du har desværre ikke flere liv tilbage");
                new Navigation(9, "").Execute();
            }
            else if (Id >= 0)
            {
                if (Id == 7) Console.WriteLine("Du færdige gjorde quizen"); 
                new Navigation(Id, "").Execute();
            }
            else if (Id == -3)
            {
                new Item("Hints", 1, -1, "Da du klarede quizen med ingen forkerte for du et hint").Execute();
                
            }
            
        }
    }
}
