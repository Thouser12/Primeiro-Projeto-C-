// ScreenSound
string welcome = "Boas vindas ao Screen Sound";
Dictionary<string, List<int>> registeredBands = new Dictionary<string, List<int>>(); // Dictionary to hold band names and their ratings
registeredBands.Add("The Beatles", new List<int> { 10, 8, 6 }); // Adding an example band to the dictionary
registeredBands.Add("Nirvana", new List<int> ()); // Adding another example band with an empty list for ratings
void ShowWelcome() // This method displays a welcome message in the console
{
    Console.WriteLine(@"
        
░██████╗░█████╗░██████╗░███████╗███████╗███╗░░██╗  ░██████╗░█████╗░██╗░░░██╗███╗░░██╗██████╗░
██╔════╝██╔══██╗██╔══██╗██╔════╝██╔════╝████╗░██║  ██╔════╝██╔══██╗██║░░░██║████╗░██║██╔══██╗
╚█████╗░██║░░╚═╝██████╔╝█████╗░░█████╗░░██╔██╗██║  ╚█████╗░██║░░██║██║░░░██║██╔██╗██║██║░░██║
░╚═══██╗██║░░██╗██╔══██╗██╔══╝░░██╔══╝░░██║╚████║  ░╚═══██╗██║░░██║██║░░░██║██║╚████║██║░░██║
██████╔╝╚█████╔╝██║░░██║███████╗███████╗██║░╚███║  ██████╔╝╚█████╔╝╚██████╔╝██║░╚███║██████╔╝
╚═════╝░░╚════╝░╚═╝░░╚═╝╚══════╝╚══════╝╚═╝░░╚══╝  ╚═════╝░░╚════╝░░╚═════╝░╚═╝░░╚══╝╚═════╝░
    ");
    Console.WriteLine(welcome);
}
void ShowMenu() // This method displays the main menu options in the console
{
    ShowWelcome(); // Call the ShowWelcome method to display the welcome message
    Console.WriteLine("\nDigite 1 para registrar uma banda"); 
    Console.WriteLine("Digite 2 para mostrar todas as bandas"); 
    Console.WriteLine("Digite 3 para avaliar uma banda"); 
    Console.WriteLine("Digite 4 para exibir a media de uma banda"); 
    Console.WriteLine("Digite -1 para sair"); 

    Console.Write("\nDigite a opção desejada: ");
    string option = Console.ReadLine()!; // Read user input for the menu option
    int optionAsInt = int.Parse(option); // Convert the input to an int

    switch (optionAsInt) // Use a switch statement to handle the different menu options
    {
        case 1:
            ResgisterBand(); // Call the method to register a band
            break;
        case 2:
            ShowBands(); // Call the method to show all bands
            break;
        case 3:
            RateBands(); // Call the method to rate a band
            break;
        case 4:
            ShowBandRating(); // Call the method to show the average rating of a band
            break;
        case -1:
            Console.WriteLine("Saindo...");
            break;
        default:
            Console.WriteLine("Opção inválida");
            break;
    }
}
void ResgisterBand() // This method handles the registration of a band
{
    Console.Clear();
    ShowTitle("Registro de Bandas"); // Display the title for the registration section
    Console.Write("Digite o nome da banda: ");
    string bandName = Console.ReadLine()!; // Read the band name from user input
    registeredBands.Add(bandName, new List<int>()); // Add the band name to the dictionary with an empty list for ratings
    Console.WriteLine($"Banda {bandName} foi registrada com sucesso!");
    Thread.Sleep(2000); // Pause for 2 seconds to allow the user to read the message
    Console.Clear();
    ShowMenu(); // Show the menu again after registration
}
void ShowBands() // This method displays all registered bands
{
    Console.Clear();
    ShowTitle("Exibindo todas as bandas registradas"); // Display the title for the bands section

    foreach (string band in registeredBands.Keys) // Use a foreach loop to iterate through the list
    {
        Console.WriteLine($"Banda: {band}"); // Display each band name
    }

    Console.WriteLine("\nPressione qualquer tecla para continuar...");
    Console.ReadKey(); // Wait for a key press before clearing the console
    Console.Clear();
    ShowMenu(); // Show the menu again after displaying bands
}
void RateBands()
{
    Console.Clear();
    ShowTitle("Avaliação de Bandas"); // Display the title for the rating section
    Console.Write("Digite o nome da banda que deseja avaliar: ");
    string bandName = Console.ReadLine()!; // Read the band name from user input
    if (registeredBands.ContainsKey(bandName))
    {
        Console.Write($"Digite a nota para a banda {bandName} (0 a 10): ");
        int rating = int.Parse(Console.ReadLine()!); // Read the rating from user input
        registeredBands[bandName].Add(rating); // Add the rating to the band's list of ratings
        Console.WriteLine($"Banda {bandName} avaliada com sucesso! Nota: {rating}");
        Thread.Sleep(2000); // Pause for 2 seconds to allow the user to read the message
        Console.Clear();
        ShowMenu(); // Show the menu again after rating the band
    }
    else
    {
        Console.WriteLine($"\nBanda {bandName} não encontrada.");
        Thread.Sleep(2000); // Pause for 2 seconds to allow the user to read the message
        Console.Clear();
        ShowMenu(); // Show the menu again if the band is not found
    }
}
void ShowBandRating() // This method calculates and displays the average rating of a band
{
    Console.Clear();
    ShowTitle("Média de Bandas"); // Display the title for the average rating section
    Console.Write("Digite o nome da banda para calcular a média: ");
    string bandName = Console.ReadLine()!; // Read the band name from user input
    if (registeredBands.ContainsKey(bandName)) // Check if the band exists in the dictionary
    {
        Console.WriteLine($"Banda: {bandName}");
        List<int> ratings = registeredBands[bandName]; // Get the list of ratings for the band
        if (ratings.Count > 0) // Check if there are any ratings for the band
        {
            double averageRating = ratings.Average(); // Calculate the average rating
            Console.WriteLine($"Média de avaliações: {averageRating:F2}"); // Display the average rating formatted to 2 decimal places
            Thread.Sleep(2000); // Pause for 2 seconds to allow the user to read the message
            Console.Clear();
            ShowMenu();
        }
        else
        {
            Console.WriteLine("Nenhuma avaliação registrada para esta banda."); // Message if no ratings are found
            Thread.Sleep(2000); // Pause for 2 seconds to allow the user to read the message
            Console.Clear();
            ShowMenu();
        }
    }
    else // If the band does not exist in the dictionary
    {
        Console.WriteLine($"\nBanda {bandName} não encontrada.");
        Thread.Sleep(2000); // Pause for 2 seconds to allow the user to read the message
        Console.Clear();
        ShowMenu();
    }
}
void ShowTitle(string title) // This method displays a title with asterisks above and below it
{
    int titleLength = title.Length; // Get the length of the title
    string asterisks = string.Empty.PadLeft(titleLength, '*'); // Create a string of asterisks with the same length as the title
    Console.WriteLine(asterisks); // Print the asterisks
    Console.WriteLine(title); // Print the title
    Console.WriteLine(asterisks + "\n"); // Print the asterisks again

}

ShowMenu(); // Start the program by showing the menu