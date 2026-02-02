using System.Security.Cryptography.X509Certificates;

namespace PrivateMultipleObjects
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("How many characters do you want to enter?");
            int maxChars;
            while (!int.TryParse(Console.ReadLine(), out maxChars))
                Console.WriteLine("Please enter a whole number");
            // array of Employee objects
            character[] chars = new character[maxChars];
            Console.WriteLine("How many players?");
            int maxPly;
            while (!int.TryParse(Console.ReadLine(), out maxPly))
                Console.WriteLine("Please enter a whole number");
            // array of Manager objects
            player[] ply = new player[maxPly];

            int choice, edit, type;
            int plyCounter = 0, charCounter = 0;
            choice = Menu();
            while (choice != 4)
            {
                Console.WriteLine("Enter 1 for Character or 2 for Player");
                while (!int.TryParse(Console.ReadLine(), out type))
                    Console.WriteLine("1 for Character or 2 for Player");
                try
                {
                    switch (choice)
                    {
                        case 1: // Add
                            if (type == 2) // Player
                            {
                                if (plyCounter <= maxPly)
                                {
                                    ply[plyCounter] = new player(); // places an object in the array instead of null
                                    ply[plyCounter].fullRespec(); // edits object
                                    plyCounter++;
                                }
                                else
                                    Console.WriteLine("The maximum number of players has been added");

                            }
                            else // Character
                            {
                                if (charCounter <= maxChars)
                                {
                                    chars[charCounter] = new character(); // places an object in the array instead of null
                                    chars[charCounter].fullRespec(); // edits object
                                    charCounter++;
                                }
                                else
                                    Console.WriteLine("The maximum number of characters has been added");
                            }

                            break;
                        case 2: //Change
                            Console.Write("Enter the record number you want to change: ");
                            while (!int.TryParse(Console.ReadLine(), out edit))
                                Console.Write("Enter the record number you want to change: ");
                            edit--;  // subtract 1 because array index begins at 0
                            if (type == 2) //player
                            {
                                while (edit > plyCounter - 1 || edit < 0)
                                {
                                    Console.Write("The number you entered was out of range, try again");
                                    while (!int.TryParse(Console.ReadLine(), out edit))
                                        Console.Write("Enter the record number you want to change: ");
                                    edit--;
                                }
                                ply[edit].fullRespec();
                            }
                            else // character
                            {
                                while (edit > charCounter - 1 || edit < 0)
                                {
                                    Console.Write("The number you entered was out of range, try again");
                                    while (!int.TryParse(Console.ReadLine(), out edit))
                                        Console.Write("Enter the record number you want to change: ");
                                    edit--;
                                }
                                chars[edit].fullRespec();
                            }
                            break;
                        case 3: // Print All
                            if (type == 2) // player
                            {
                                for (int i = 0; i < plyCounter; i++)
                                    ply[i].display();
                            }
                            else // character
                            {
                                for (int i = 0; i < charCounter; i++)
                                    chars[i].display();
                            }
                            break;
                        default:
                            Console.WriteLine("You made an invalid selection, please try again");
                            break;
                    }
                }


                catch (IndexOutOfRangeException e)
                {
                    Console.WriteLine(e.Message);
                }
                catch (FormatException e)
                {
                    Console.WriteLine(e.Message);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
                choice = Menu();
            }
        }
        private static int Menu()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Please make a selection from the menu");
            Console.WriteLine("1-Add  2-Change  3-Print  4-Quit");
            int selection = 0;
            while (selection < 1 || selection > 4)
                while (!int.TryParse(Console.ReadLine(), out selection))
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("1-Add  2-Change  3-Print  4-Quit");
                    Console.ForegroundColor = ConsoleColor.Gray;
                }
            Console.ForegroundColor = ConsoleColor.Gray;
            return selection;
        }
    }
    class character
    {
        private int _health;
        private int _armor;
        private int _speed;
        public character(int hp, int ac, int spd)
        {
            _health = hp;
            _armor = ac;
            _speed = spd;
        }
        public character()
        {
            _health = 0;
            _armor = 0;
            _speed = 0;
        }
        public void setHealth(int value)
            { _health = value; }
        public void setArmor(int value)
            { _armor = value; }
        public void setSpeed(int value)
            { _speed = value; }
        public int getHealth()
            { return this._health; }
        public int getArmor()
            { return this._armor; }
        public int getSpeed()
            { return this._speed; }
        virtual public void display()
        {
            Console.WriteLine($"hp:{_health} | ac:{_armor} | spd:{_speed}");
        }
        virtual public void fullRespec()
        {
            Console.WriteLine("New Health: ");
            _health = int.Parse(Console.ReadLine());
            Console.WriteLine("New Armor: ");
            _armor = int.Parse(Console.ReadLine());
            Console.WriteLine("New Speed: ");
            _speed = int.Parse(Console.ReadLine());
        }
    }
    class player : character
    {
        private string name;
        private string displayName;
        public player(int hp, int ac, int spd, string name, string displayName)
            : base(hp, ac, spd)
        {
            name = name;
            displayName = displayName;
        }
        public player()
            : base()
        {
            name = "";
            displayName = "";
        }
        public void setName(string value)
        { name = value; }
        public void setDisplayName(string value)
        { displayName = value; }
        public string getName()
        { return this.name; }
        public string getDisplayName()
        { return this.displayName; }
        override public void display()
        {
            Console.WriteLine($"Player:{name} is playing as {displayName}.");
            Console.WriteLine($"hp:{getHealth()} | ac:{getArmor()} | spd:{getSpeed()}");
        }
        override public void fullRespec()
        {
            Console.WriteLine("New Health: ");
            setHealth(int.Parse(Console.ReadLine()));
            Console.WriteLine("New Armor: ");
            setArmor(int.Parse(Console.ReadLine()));
            Console.WriteLine("New Speed: ");
            setSpeed(int.Parse(Console.ReadLine()));
            Console.WriteLine("New Name: ");
            name = Console.ReadLine();
            Console.WriteLine("New Display-Name: ");
            displayName = Console.ReadLine();
        }
    }
}
