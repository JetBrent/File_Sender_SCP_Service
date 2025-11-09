using System.Reflection.PortableExecutable;

namespace File_Sender_SCP_Service
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* Searchables Format is as follows:
            * 1. Destination User Name
            * 2. Destination IP Address
            * 3. Destination File Path
            * 4. Source File Path
            * 5. Remaining Documents
            */

            Console.WriteLine("Welcome to the Windows SCP scipt.\n");

            // Initialize the paths

            string exePath = AppDomain.CurrentDomain.BaseDirectory;
            string searchablesPath = Path.Combine(exePath, "Searchables.txt");
            string sourceFilePath = "";
            string destinationUsername = "";
            string destinationIPAddress = "";
            string destinationFilePath = "";
            List<string> documentList = new List<string>();

            if (File.Exists(searchablesPath))
            {
                using (StreamReader reader = new StreamReader(searchablesPath))
                {
                    // Read the Searchables.txt in the same directory and fill up the variables above

                    List<string> readLines = new List<string>();

                    string? line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        readLines.Add(line);
                        Console.WriteLine($"Line was read : {line}");
                    }

                    destinationUsername = readLines[0];
                    destinationIPAddress = readLines[1];
                    destinationFilePath = readLines[2];
                    sourceFilePath = readLines[3];

                    int listCount = readLines.Count;
                    int ctr = 4;

                    while (ctr < listCount)
                    {
                        string sourceAndDocumentPath = string.Concat("\"", sourceFilePath, "/", readLines[ctr], "\"");
                        documentList.Add(sourceAndDocumentPath);
                        ctr++;
                    }
                }
            }
            else
            {
                Console.WriteLine("Searchables.txt is missing. Please create and fill up the searchables.txt and try again.");
                Console.ReadLine();
                return;
            }

            // Run the SCP command

            try
            {
                foreach (string sourceAndDocumentPath in documentList)
                {
                    string strCMDTXT = $"scp {sourceAndDocumentPath} {destinationUsername}@{destinationIPAddress}:/{destinationFilePath}";
                    Console.WriteLine($"\nRunning Command : {strCMDTXT}");
                    System.Diagnostics.Process.Start("cmd.exe", $"/C \"{strCMDTXT}\"");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error Encountered : {ex.Message}");
            }
            Console.WriteLine("\nEnd Script.");
        }
    }
}
