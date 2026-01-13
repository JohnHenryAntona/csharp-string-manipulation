/*
String Manipulation and Character Counting Program
This program reverses a message, counts the occurrences of a specific character,
and displays the results to the console.
*/

// Original message to be processed
string originalMessage = "The quick brown fox jumps over the lazy dog.";

// Convert the string into a character array for manipulation
char[] message = originalMessage.ToCharArray();

// Reverse the order of characters in the array
Array.Reverse(message);

// Counter to track occurrences of the target character
int letterCount = 0;

// Iterate through each character in the reversed array
foreach (char letter in message)
{
    // Check if the current character matches the target character 'o'
    if (letter == 'o')
    {
        letterCount++;
    }
}

// Reconstruct the string from the reversed character array
string newMessage = new String(message);

// Display the reversed message
Console.WriteLine(newMessage);

// Display the count of the target character
Console.WriteLine($"'o' appears {letterCount} times.");