using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PublicFuctionMeth
{
    public static class FileOperatorHelper
    {
        /// <summary>
        /// 使用 Robocopy 复制目录及其内容
        /// </summary>
        /// <param name="sourcePath">源目录路径</param>
        /// <param name="destinationPath">目标目录路径</param>
        /// <param name="options">Robocopy 选项 (默认为常用优化设置)</param>
        /// <returns>是否成功 (true=成功, false=失败)</returns>
        public static bool Robocopy(string sourcePath, string destinationPath, string options = null)
        {
            if (string.IsNullOrWhiteSpace(options))
            {
                // 常用优化参数:
                // /E - 包含子目录(包括空目录)
                // /ZB - 使用可重启模式，如果拒绝访问则使用备份模式
                // /MT:32 - 使用32个线程(可根据CPU核心数调整)
                // /R:1 - 只重试1次(默认是1百万次!)
                // /W:1 - 重试等待1秒(默认30秒)
                // /NP - 不显示进度百分比
                // /NFL - 不记录文件名
                // /NDL - 不记录目录名
                options = "/E /ZB /MT:32 /R:1 /W:1 /NP /NFL /NDL /V /FP /TS /LOG+:C:\\debug.log";
            }

            try
            {
                if (Directory.Exists(destinationPath))
                {
                    Directory.Delete(destinationPath, true);
                    Directory.CreateDirectory(destinationPath);
                }
                else
                {
                    Directory.CreateDirectory(destinationPath);
                }

                var process = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        FileName = "robocopy",
                        Arguments = $"\"{sourcePath}\" \"{destinationPath}\" {options}",
                        UseShellExecute = false,
                        CreateNoWindow = true,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true
                    }
                };

                Console.WriteLine($"开始复制: {sourcePath} -> {destinationPath}");
                Console.WriteLine($"执行命令: robocopy \"{sourcePath}\" \"{destinationPath}\" {options}");

                process.Start();
                string output = process.StandardOutput.ReadToEnd();
                string errors = process.StandardError.ReadToEnd();
                process.WaitForExit();

                // Robocopy 的退出代码含义:
                // 0-7 = 成功
                // 8+ = 发生了错误
                if (process.ExitCode > 7)
                {
                    Console.WriteLine($"Robocopy 复制出错，退出代码: {process.ExitCode}");
                    Console.WriteLine("错误输出:");
                    Console.WriteLine(errors);
                    return false;
                }

                Console.WriteLine("复制完成");
                Console.WriteLine(output);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"执行 Robocopy 出错: {ex.Message}");
                return false;
            }
        }

        public static bool CopyFilesInParallel(string sourceDir, string targetDir, out string mes)
        {
            {
                mes = "";
                try
                {
                    if (!Directory.Exists(sourceDir))
                    {
                        mes += "需复制的文件夹路径不存在:" + sourceDir;
                        return false;
                    }
                    string[] files = Directory.GetFiles(sourceDir, "*", SearchOption.AllDirectories);

                    ParallelLoopResult result = Parallel.ForEach(files, new ParallelOptions() { MaxDegreeOfParallelism = 10 }, file =>
                         {
                             try
                             {
                                 string fileName = Path.GetFileName(file);
                                 if (!Directory.Exists(targetDir))
                                 {
                                     Directory.CreateDirectory(targetDir);
                                 }
                                 string destPath = targetDir + "\\" + fileName;
                                 File.Copy(file, destPath, true);
                             }
                             catch (Exception ex)
                             {
                                 Log.Error("传输文件出现异常__" + file + ":" + ex.Message);
                             }
                         });

                    return true;
                }
                catch (Exception ex)
                {
                    mes += "并行传输文件时出现异常::" + ex.Message;
                    return false;
                }

            }

        }


    

    }
}
