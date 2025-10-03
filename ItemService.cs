using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spillet
{
    public static class ItemService
    {
        //Items Hints
        public static Item Hints = new Item("Hints", 2, -1, "Hints kan du bruge i quizen.");

        

        //Item Quiz
        public static Item Kjole = new Item("RainaKjole", 0, -1, "Du tager nogle skidt hen mod kjolen. Hvor du opdager at det Rainas kjole. Problemmet er at ud af kjolen kommer et monster med spørgsmål.");
        public static Item Obelisk = new Item("Obelisk", 0, -1, "Obelisk har nogle krav før man for lov at røre denne. Denne gang er det en quiz du skal tage.");
        public static Item PictureFrame = new Item("PictureFrame", 0, -1, "Efter næmmere inspection ser du at det er Ward og Skye foran en hydra byggning.");
        public static Item ManWall = new Item("ManWall", 0, -1, "Manden i væggen");
        public static Item Coulson = new Item("Coulson", 0, -1, "Du trykker på knappen og foran dig kommer nogle spørgsmål op.");



        //Item for Inventory
        public static List<Item> Items = new List<Item>();

        public static Item Shield = new Item("Skjold", 1, -1, "Du kan bruge dette som et skjold i en quiz. Dette betyder at du ikke svare men eller ikke mister liv.");
        public static Item Soap = new Item("Sæbe", 1, -1, "Sæben kan ikke rigtig noget... endnu");
        public static Item Gravitonium = new Item("Gravity", 1, -1, "Gravitonium kan ikke rigtig noget... endnu");
        public static Item BlueSword = new Item("Blåt Sværd", 1, -1, "Blåt Sværd kan ikke rigtig noget... endnu");
        public static Item Suit = new Item("Jakkesæt", 1, -1, "Suit kan ikke rigtig noget... endnu");




    }
}
