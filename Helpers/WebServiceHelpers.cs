using Newtonsoft.Json;
using System;
using System.Diagnostics;
using System.IO;

namespace ARIDotNetCoreAutomationFrameWork.Helpers
{
    public class WebServiceHelpers
    {
        /// <summary>
        /// Execute Postman collection with c# using Newman command tool
        /// </summary>
        /// <param name="directory">Working directory to execute command and gererate report</param>
        /// <param name="collectionFile">Postman collection file</param>
        /// <param name="collectionFolder">Postman collection folder</param>
        /// <param name="globalFile">Postman global variable file</param>
        /// <param name="environmentFile">Postman environment variable file</param>
        /// <param name="inputsFile">Input command file</param>
        /// <param name="iterationCount">Iteration count to execute Postman collection</param>
        /// <param name="exportGlobalFiles">Export Postman global variable file</param>
        /// <param name="exportEnvironmentFile">Export Postman environment variable file</param>
        /// <param name="waitForReportSeconds">Wait time for report in Seconds</param>
        /// <returns></returns>
        public static string ExecuteNewman(string directory, string collectionFile, string collectionFolder = "", string globalFile = "", string environmentFile
            = "", string inputsFile = "", int iterationCount = 0, string exportGlobalFiles = "", string exportEnvironmentFile = "", int waitForReportSeconds = 10)
        {
            string result = string.Empty;
            string newmanDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"npm");
            string reportDir = Path.Combine(directory, @"newman");

            //calculation iteration path if not given
            if (inputsFile.Length > 0 & iterationCount == 0)
            {
                iterationCount = GetInputsIterationCount(directory, inputsFile);
            }
            if (Directory.Exists(reportDir)) Directory.Delete(reportDir, true);

            Process proc = new Process();
            ProcessStartInfo processStartInfo = new ProcessStartInfo();
            processStartInfo.UseShellExecute = false;
            processStartInfo.WorkingDirectory = directory;
            processStartInfo.FileName = Path.Combine(newmanDir, @"newman.cmd");
            processStartInfo.Verb = "runas";
            processStartInfo.WindowStyle = ProcessWindowStyle.Hidden;
            proc.StartInfo = processStartInfo;

            string command = string.Concat("run ", collectionFile, " -k ");
            if (!string.IsNullOrEmpty(collectionFolder)) command = string.Concat(command, " --folder ", collectionFolder);
            if (!string.IsNullOrEmpty(globalFile)) command = string.Concat(command, " -g ", globalFile);
            if (!string.IsNullOrEmpty(environmentFile)) command = string.Concat(command, " -e ", environmentFile);
            if (!string.IsNullOrEmpty(inputsFile)) command = string.Concat(command, " -d ", inputsFile);
            if (iterationCount > 0) command = string.Concat(command, " -n ", iterationCount.ToString());
            if (!string.IsNullOrEmpty(exportGlobalFiles)) command = string.Concat(command, " -export-globals ", exportGlobalFiles);
            if (!string.IsNullOrEmpty(exportEnvironmentFile)) command = string.Concat(command, " -export-environment ", exportEnvironmentFile);
            command = string.Concat(command, " -r html");
            processStartInfo.Arguments = command;

            proc.Start();
            proc.WaitForExit();
            //return content
            try
            {
                //give newman time to create report
                for (int x = 1; x <= waitForReportSeconds; x++)
                {
                    if (Directory.Exists(reportDir)) break;
                    System.Threading.Thread.Sleep(1000);
                }
                DirectoryInfo reportDirInfo = new DirectoryInfo(reportDir);

                foreach (FileInfo f in reportDirInfo.GetFiles())
                {
                    result = File.ReadAllText(Path.Combine(reportDir, f.Name));
                    break;
                }
            }
            catch (Exception e)
            {
                result = "Error : " + e.ToString() + "in " + collectionFile;
            }
            return result;
        }

        /// <summary>
        /// Get JSON array count fron JSON file
        /// </summary>
        /// <param name="directory">Directory path</param>
        /// <param name="inputsFile">JSON file name</param>
        /// <returns>JSON array count</returns>
        private static int GetInputsIterationCount(string directory, string inputsFile)
        {
            string filepath = Path.Combine(directory, inputsFile).Replace(@".\", "");
            string json = File.ReadAllText(filepath);
            dynamic jsonArray = JsonConvert.DeserializeObject(json);
            return jsonArray.Count;
        }
    }
}
