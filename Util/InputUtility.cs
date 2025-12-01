namespace EmployeeHierarchy.Util {
    public static class InputUtility {

        /// <summary>
        /// Wait for a user to press a key
        /// </summary>
        /// <param name="userInput"></param>
        /// <param name="prompt"></param>
        /// <returns>the KeyChar of the input as a string</returns>
        public static bool TryGetKeyInput(out string userInput, string prompt = "") {
            if (!string.IsNullOrEmpty(prompt)) ConsoleUtility.PrintCentered(prompt);

            userInput = Console.ReadKey().KeyChar.ToString() ?? "";

            if (string.IsNullOrEmpty(userInput)) {
                ConsoleUtility.PrintCentered("No Input Recieved");
                return false;
            }

            else return true;
        }

        /// <summary>
        /// Wait for the user to input a string and press enter
        /// </summary>
        /// <param name="userInput"></param>
        /// <param name="prompt"></param>
        /// <returns>the string inputted</returns>
        public static bool TryGetInput(out string userInput, string prompt = "", ConsoleColor textColour = ConsoleColor.Green, bool newLineInput = false) {
            if (!string.IsNullOrEmpty(prompt)) ConsoleUtility.PrintCentered(prompt, textColour, newLineInput); 

            Console.ForegroundColor = ConsoleColor.Green;
            if (newLineInput) Console.SetCursorPosition((Console.WindowWidth) / 2, Console.CursorTop);
            userInput = Console.ReadLine() ?? "";

            if (string.IsNullOrEmpty(userInput)) {
                ConsoleUtility.PrintCentered("No Input Recieved");
                return false;
            }
            
            else return true;
        }

        public static string GetInput(string prompt = "", ConsoleColor textColour = ConsoleColor.Green, bool newLineInput = false) {
            if (!string.IsNullOrEmpty(prompt)) ConsoleUtility.PrintCentered(prompt, textColour, newLineInput); 
            string userInput = Console.ReadLine() ?? "";
            return userInput;
        }

        /// <summary>
        /// Wait for any key to be pressed
        /// </summary>
        public static void WaitForAnyInput() {
            ConsoleUtility.PrintCentered("Press any key to continue!");
            Console.ReadKey();
        }

    }
}
