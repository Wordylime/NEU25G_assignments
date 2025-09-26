


Console.Write("Enter some numbers and letters please: ");

string userEntry = Console.ReadLine();

long total = 0;

for (int i = 0; i < userEntry.Length; i++)
{
    if (char.IsLetter(userEntry[i]))

        continue;

    for (int a = i + 1; a < userEntry.Length; a++)
    {
        if (char.IsLetter(userEntry[a]))

            break;

        if (userEntry[i] == userEntry[a])
        {
            bool duplicate = false;

            for (int b = i + 1; b < a; b++)
            {
                if (userEntry[i] == userEntry[b])
                {
                    duplicate = true;

                    break;
                }
            }
            if (duplicate)

                continue;

            string numSequence = userEntry.Substring(i, a - i + 1);

            for (int c = 0; c < userEntry.Length; c++)
            {
                if (c >= i && c <= a) Console.ForegroundColor = ConsoleColor.Blue;

                else Console.ForegroundColor = ConsoleColor.White;

                Console.Write(userEntry[c]);
            }
            Console.ForegroundColor = ConsoleColor.White;

            total += long.Parse(numSequence);

            Console.Write($"\n");

        }
    }
}

if (total > 0) Console.Write($"\nSum: {total}\n");



// Pontus Öberg NEU25G

