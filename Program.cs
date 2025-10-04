using System.Text.RegularExpressions;
using System.Web;

namespace NotionHtmlToPdfLinks;

class Program
{
    static int counter = 0;
    static void Main(string[] args)
    {
        string folder = "NotionFiles";
        string[] dir = Directory.GetFiles(folder, "*.html");

        Dictionary<string, string> fileMap = new Dictionary<string, string>();

        foreach (var path in dir)
        {
            string title = getFileTitle(path);
            fileMap[Path.GetFileName(path)] = Path.GetFileNameWithoutExtension(title) + ".pdf";
        }

        for (int i = 0; i < dir.Length; i++)
        {
            string fileTitle = getFileTitle(dir[i]);
            replaceHref(dir[i], fileMap);
            string newFilePath = Path.Combine(folder, fileTitle);
            changeName(dir[i], newFilePath);
        }


        /*
        string filename = "Explore 261340b17c4980f9aa9be784a359d0d4.html";

        string newFilename = "Explore.html";
        string oldFilePath = Path.Combine(folder, filename);

        string newFilePath = Path.Combine(folder, newFilename);

        try
        {
            File.Move(oldFilePath, newFilePath);

            Console.WriteLine($"File {filename} -> {newFilename}");
        }
        catch (IOException ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
        */

    }

    static string getFileTitle(string path)
    {
        string[] html = File.ReadAllLines(path);
        string line = html[0];
        string pattern = @"<title>(.*?)<\/title>";
        Match match = Regex.Match(line, pattern);
        if (!match.Success)
        {
            throw new ArgumentException($"No file name! {path}");
        }
        string res = match.Groups[1].Value;
        if (res.Contains("/"))
        {
            res = res.Replace("/", " ");
        }

        string filename = res + Path.GetExtension(path);
        return filename;
    }

    static void changeName(string oldFilePath, string newFilePath)
    {
        try
        {
            File.Move(oldFilePath, newFilePath);
        }
        catch (IOException ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }

    static void replaceHref(string filepath, Dictionary<string, string> fileMap)
    {
        string html = File.ReadAllText(filepath);
        string pattern = @"<a href=""(.*?)"">";
        Regex regex = new Regex(pattern);
        MatchCollection matches = regex.Matches(html);

        foreach (Match match in matches)
        {
            string originalHref = match.Groups[1].Value;

            if (originalHref.Contains(".png")) { continue; }
            if (originalHref.Contains(".pdf")) { continue; }
            if (originalHref.Contains("mailto:")) { continue; }

            string hrefDecoded = HttpUtility.UrlDecode(originalHref);
            string hrefFile = Path.GetFileName(hrefDecoded);
            counter++;
            if (fileMap.ContainsKey(hrefFile))
            {
                string newPdfName = fileMap[hrefFile];
                html = html.Replace(originalHref, newPdfName);
                Console.WriteLine($"✔ Replaced {originalHref} -> {newPdfName} ---- {counter}");
            }
            else
            {
                Console.WriteLine($"⚠ No match found for {originalHref} ---- {counter}");
            }
        }
        File.WriteAllText(filepath, html);
    }
            /*
            string pdfHref = Path.ChangeExtension(hrefWithSpace, ".pdf");

            string newPath = Path.Combine(Path.GetDirectoryName(filepath), pdfHref);
            if (File.Exists(newPath))
            {
                string filename = getFileTitle(newPath);
                Console.WriteLine($"Link target: {filename}");
            }
            else
            {
                Console.WriteLine($"⚠ Missing file for link: {newPath}");
            }

            html = html.Replace(originalHref, pdfHref);
        }

        File.WriteAllText(filepath, html);
        Console.WriteLine($"Updated links in {filepath}");
        */
    static void replaceOldFileName(Match match)
    {
        
    }
}
