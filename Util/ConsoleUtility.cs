/*
 for quick reference
━ ┃ ┓ ┏ ┛ ┗ ┫ ┣ ╋ ┻ ┳
═ ║ ╗ ╔ ╝ ╚ ╣ ╠ ╬ ╩ ╦
 
 */

namespace EmployeeHierarchy.Util {
    public static class ConsoleUtility {
        /// <summary>
        /// Prints a heading with a border to the width of the console
        /// </summary>
        /// <param name="text"></param>
        /// <param name="color"></param>
        public static void PrintHeading(string text, ConsoleColor color = ConsoleColor.Green) {
            int consoleWidth = Console.WindowWidth;
            int padding = (consoleWidth - text.Length) / 2;

            Console.ForegroundColor = color;
            Console.WriteLine(new string('═', consoleWidth));
            Console.WriteLine(new string(' ', padding) + text);
            Console.WriteLine(new string('═', consoleWidth));
            Console.ResetColor();
            Console.WriteLine();
        }

        /// <summary>
        /// Prints a list of options to the center of the console, numbering them
        /// </summary>
        /// <param name="options"></param>
        /// <param name="color"></param>
        public static void PrintOptionMenu(IEnumerable<string> options, ConsoleColor color = ConsoleColor.Green) {
            int consoleWidth = Console.WindowWidth;
            int consoleHeight = Console.WindowHeight;
            var optionsList = options.ToList();

            // Find the longest option for consistent width
            int maxOptionLength = optionsList.Max(o => o.Length);
            int menuWidth = Math.Max(maxOptionLength + 10, 40);

            // Calculate vertical spacing
            int totalLines = optionsList.Count * 2;
            int topPadding = (consoleHeight - totalLines - 4) / 2; // Leave room for heading

            // Add top padding
            for (int i = 0; i < topPadding; i++) {
                Console.WriteLine();
            }

            // Print each option centered
            Console.ForegroundColor = color;
            for (int i = 0; i < optionsList.Count; i++) {
                string option = $"{i + 1}. {optionsList[i]}";
                int leftPadding = (consoleWidth - option.Length) / 2;

                Console.WriteLine(new string(' ', leftPadding) + option);
                Console.WriteLine(); // Blank line between options
            }

            Console.ResetColor();
        }

        /// <summary>
        /// Prints given string at the center of the line
        /// </summary>
        /// <param name="text"></param>
        /// <param name="color"></param>
        public static void PrintCentered(string text, ConsoleColor color = ConsoleColor.Green, bool writeLine = true) {
            int consoleWidth = Console.WindowWidth;
            int leftPadding = (consoleWidth - text.Length) / 2;

            Console.ForegroundColor = color;
            if (writeLine) Console.WriteLine(new string(' ', leftPadding > 0 ? leftPadding : 0) + text);
            else Console.Write(new string(' ', leftPadding) + text);
        }

        /// <summary>
        /// Prints a fullscreen bordered table.
        /// </summary>
        /// <remarks>
        /// The number of columns depends on the headers passed in, and separate the rows into pages depending the height of the console.
        /// </remarks>
        public static void PrintTable(string[] headers, List<string[]> rows, float screenHeightProportion = 0.8f, ConsoleColor color = ConsoleColor.Green) {
            int consoleHeight = Console.WindowHeight;
            int consoleWidth = Console.WindowWidth;

            // Calculate column width
            int borderChars = headers.Length + 1;
            int availableWidth = consoleWidth - borderChars;
            int columnWidth = availableWidth / headers.Length;

            // Calculate table dimensions
            int tableWidth = (columnWidth * headers.Length) + borderChars;
            int leftMargin = (consoleWidth - tableWidth) / 2;
            string margin = new string(' ', Math.Max(0, leftMargin));

            // Calculate max rows per page
            int maxHeight = (int)(consoleHeight * screenHeightProportion);
            int headerLines = 3; // top border, header row, separator
            int footerLines = 2; // bottom border + instruction line
            int maxRowsPerPage = maxHeight - headerLines - footerLines;

            // Split rows into pages
            List<List<string[]>> pages = SplitIntoPages(rows, maxRowsPerPage);

            int currentPage = 0;
            bool quitStatus = false;

            // loop while until quit
            while (!quitStatus) {
                Console.Clear();
                PrintPage(headers, pages[currentPage], columnWidth, margin, color);

                // Show page info and navigation
                Console.WriteLine();
                Console.ForegroundColor = color;
                PrintCentered($"Page {currentPage + 1} of {pages.Count}");

                PrintCentered("Press any A for previous page, D for next page, or 'Q' to quit...");

                if (InputUtility.TryGetKeyInput(out string key)) {
                    Console.WriteLine(key);

                    currentPage = key switch {
                        "a" => currentPage > 0 ? currentPage - 1 : 0,
                        "d" => currentPage < pages.Count - 1 ? currentPage + 1 : pages.Count - 1,
                        _ => currentPage
                    };

                    if (key.Equals("q")) quitStatus = true;

                }
            }
        }

        private static List<List<string[]>> SplitIntoPages(List<string[]> rows, int rowsPerPage) {
            var pages = new List<List<string[]>>();

            for (int i = 0; i < rows.Count; i += rowsPerPage) {
                var page = rows.Skip(i).Take(rowsPerPage).ToList();
                pages.Add(page);
            }

            // If no rows, return at least one empty page
            if (pages.Count == 0) {
                pages.Add(new List<string[]>());
            }

            return pages;
        }

        private static void PrintPage(string[] headers, List<string[]> rows, int columnWidth, string margin, ConsoleColor color) {
            // Helper to center text in a column
            string CenterText(string text, int width) {
                if (text.Length >= width) return text.Substring(0, width);
                int leftPad = (width - text.Length) / 2;
                int rightPad = width - text.Length - leftPad;
                return new string(' ', leftPad) + text + new string(' ', rightPad);
            }

            // Top border
            Console.ForegroundColor = color;
            Console.WriteLine(margin + "╔" + string.Join("╦", headers.Select(_ => new string('═', columnWidth))) + "╗");

            // Headers
            Console.Write(margin + "║");
            for (int i = 0; i < headers.Length; i++) {
                Console.Write(CenterText(headers[i], columnWidth) + "║");
            }
            Console.WriteLine();

            // Separator
            Console.WriteLine(margin + "╠" + string.Join("╬", headers.Select(_ => new string('═', columnWidth))) + "╣");

            // Data rows
            foreach (var row in rows) {
                Console.Write(margin + "║");
                for (int i = 0; i < headers.Length; i++) {
                    string cell = i < row.Length ? row[i] : "";
                    Console.Write(CenterText(cell, columnWidth) + "║");
                }
                Console.WriteLine();
            }

            // Bottom border
            Console.ForegroundColor = color;
            Console.WriteLine(margin + "╚" + string.Join("╩", headers.Select(_ => new string('═', columnWidth))) + "╝");
        }



    }
}
