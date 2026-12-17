namespace ConsoleAppPuissance4
{
    internal class Program
    {
        // Initialise le plateau de jeu
        static void NewGame(int[,] tab)
        {
            for (int ligne = 0; ligne < tab.GetLength(0); ligne++)
            {
                for (int colonne = 0; colonne < tab.GetLength(1); colonne++)
                {
                    tab[ligne, colonne] = 0;
                }
            }
        }

        // Affiche le plateau de jeu
        static void DisplayGame(int[,] tab)
        {
            Console.WriteLine("+---+---+---+---+---+---+---+");

            for (int ligne = 0; ligne < tab.GetLength(0); ligne++)
            {
                Console.Write("|");

                for (int colonne = 0; colonne < tab.GetLength(1); colonne++)
                {
                    Console.Write(" " + PlayerToChar(tab[ligne, colonne]) + " |");
                }

                Console.WriteLine();
                Console.WriteLine("+---+---+---+---+---+---+---+");
            }

            Console.WriteLine("  1   2   3   4   5   6   7");
        }

        // Convertit le numéro du joueur en caractère
        static char PlayerToChar(int player)
        {
            if (player == 1)
            {
                return 'X';
            }
            else if (player == 2)
            {
                return 'O';
            }
            else
            {
                return ' ';
            }
        }

        // Place un jeton dans une colonne
        static bool PlaceToken(int[,] tab, int column, int player)
        {
            for (int ligne = tab.GetLength(0) - 1; ligne >= 0; ligne--)
            {
                if (tab[ligne, column] == 0)
                {
                    tab[ligne, column] = player;
                    return true;
                }
            }

            return false;
        }

        // Vérifie si un joueur a gagné
        static bool CheckWin(int[,] tab, int player)
        {
            int[,] directions =
            {
                { 0, 1 },   // Horizontal
                { 1, 0 },   // Vertical
                { 1, 1 },   // Diagonale descendante
                { 1, -1 }   // Diagonale montante
            };

            for (int ligne = 0; ligne < tab.GetLength(0); ligne++)
            {
                for (int colonne = 0; colonne < tab.GetLength(1); colonne++)
                {
                    if (tab[ligne, colonne] != player)
                    {
                        continue;
                    }

                    for (int direction = 0;
                         direction < directions.GetLength(0);
                         direction++)
                    {
                        int count = 1;

                        int nextLigne =
                            ligne + directions[direction, 0];

                        int nextColonne =
                            colonne + directions[direction, 1];

                        while (
                            nextLigne >= 0 &&
                            nextLigne < tab.GetLength(0) &&
                            nextColonne >= 0 &&
                            nextColonne < tab.GetLength(1) &&
                            tab[nextLigne, nextColonne] == player
                        )
                        {
                            count++;

                            nextLigne += directions[direction, 0];
                            nextColonne += directions[direction, 1];
                        }

                        if (count >= 4)
                        {
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        // Vérifie si le plateau est plein
        static bool IsBoardFull(int[,] tab)
        {
            for (int colonne = 0; colonne < tab.GetLength(1); colonne++)
            {
                if (tab[0, colonne] == 0)
                {
                    return false;
                }
            }

            return true;
        }

        static void Main(string[] args)
        {
            int[,] gameTab = new int[6, 7];

            int player = 1;
            int column;

            NewGame(gameTab);

            while (true)
            {
                // Efface l'ancien affichage avant de redessiner le plateau
                Console.Clear();

                DisplayGame(gameTab);

                Console.WriteLine();
                Console.WriteLine(
                    $"Joueur {player}, entrez le numéro de la colonne " +
                    "(1 à 7) :"
                );

                string input = Console.ReadLine();

                // Vérifie que l'entrée est bien un nombre entre 1 et 7
                if (!int.TryParse(input, out column) ||
                    column < 1 ||
                    column > 7)
                {
                    Console.WriteLine();
                    Console.WriteLine(
                        "Entrée invalide. Veuillez entrer un numéro " +
                        "de colonne entre 1 et 7."
                    );

                    Console.WriteLine("Appuyez sur une touche pour continuer...");
                    Console.ReadKey();

                    continue;
                }

                // Les colonnes affichées vont de 1 à 7,
                // mais les indices du tableau vont de 0 à 6
                column--;

                // Essaie de placer le jeton
                if (!PlaceToken(gameTab, column, player))
                {
                    Console.WriteLine();
                    Console.WriteLine(
                        "Cette colonne est pleine. " +
                        "Veuillez choisir une autre colonne."
                    );

                    Console.WriteLine("Appuyez sur une touche pour continuer...");
                    Console.ReadKey();

                    continue;
                }

                // Vérifie si le joueur vient de gagner
                if (CheckWin(gameTab, player))
                {
                    Console.Clear();
                    DisplayGame(gameTab);

                    Console.WriteLine();
                    Console.WriteLine(
                        $"Félicitations ! Le joueur {player} a gagné !"
                    );

                    break;
                }

                // Vérifie si la partie est nulle
                if (IsBoardFull(gameTab))
                {
                    Console.Clear();
                    DisplayGame(gameTab);

                    Console.WriteLine();
                    Console.WriteLine("Match nul ! Le plateau est rempli.");

                    break;
                }

                // Change de joueur
                player = player == 1 ? 2 : 1;
            }

            Console.WriteLine();
            Console.WriteLine("Appuyez sur une touche pour fermer le jeu...");
            Console.ReadKey();
        }
    }
}