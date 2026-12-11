using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;

using BeanChamp = bean.Champ;

namespace chatbot.utils
{
    public class AntRunner
    {
  private static Logger logger = Logger.getLogger(typeof(AntRunner).getName());
  private string antExecutable;
  public AntRunner(string antExecutable) {
    this.antExecutable = antExecutable;
  }
  public virtual int runAnt(string projectDir, string target, string buildFile) {
    int exitCode = -1;
    try {
      ProcessBuilder pb;
      if (buildFile != null && !buildFile.isEmpty()) {
        if (target != null && !target.isEmpty()) {
          pb = new ProcessBuilder(new string[] { this.antExecutable, "-f", buildFile, target });
        } else {
          pb = new ProcessBuilder(new string[] { this.antExecutable, "-f", buildFile });
        }
      } else if (target != null && !target.isEmpty()) {
        pb = new ProcessBuilder(new string[] { this.antExecutable, target });
      } else {
        pb = new ProcessBuilder(new string[] { this.antExecutable });
      }
      pb.directory(new JFile(projectDir));
      pb.redirectErrorStream(true);
      logger.info("Running: " + JString.join(" ", pb.command()) + " in " + projectDir);
      JProcess process = pb.start();
      using (BufferedReader reader = new BufferedReader(new InputStreamReader(process
              .getInputStream()))) {
        string line;
        while ((line = reader.readLine()) != null) {
          logger.fine("[ANT] " + line);
        }
      }
      exitCode = process.waitFor();
      logger.info("Ant finished with exit code: " + exitCode);
    }
    catch (IOException e) {
      logger.log(Level.SEVERE, "Ant execution failed", e);
    } catch (InterruptedException e) {
      JThread.currentThread().interrupt();
      logger.log(Level.SEVERE, "Ant execution interrupted", e);
    }
    return exitCode;
  }
    }
}
