namespace OSL_Utils
{
    /// <summary>
    /// Provides methods for manipulating files.
    /// </summary>
    public static class File
    {
        /// <summary>
        /// Logger for the class.
        /// </summary>
        private static readonly Logger _logger = new("File");

        /// <summary>
        /// Write string content to a file.
        /// </summary>
        /// <param name="filePath">File path</param>
        /// <param name="content">String to write</param>
        /// <returns>True if write is ok</returns>
        public static bool Write(string filePath, string content)
        {
            try
            {
                // Temporary file then move: a crash during the write never leaves a truncated file
                string temporaryPath = filePath + ".tmp";
                System.IO.File.WriteAllText(temporaryPath, content);
                System.IO.File.Move(temporaryPath, filePath, overwrite: true);
                _logger.Log(LoggingLevel.DEBUG, nameof(Write), $"Data write in file {filePath} successfully");
                return true;
            }
            catch (Exception e)
            {
                _logger.Log(LoggingLevel.ERROR, nameof(Write), $"Data not write in file {filePath}, {e.Message}");
            }
            return false;
        }

        /// <summary>
        /// Write byte content to a file.
        /// </summary>
        /// <param name="filePath">File Path</param>
        /// <param name="content">Byte to write</param>
        /// <returns>True if write is ok</returns>
        public static bool Write(string filePath, byte[] content)
        {
            try
            {
                System.IO.File.WriteAllBytes(filePath, content);
                _logger.Log(LoggingLevel.DEBUG, nameof(Write), $"Data write un file {filePath} successfully");
                return true;
            }
            catch (Exception e)
            {
                _logger.Log(LoggingLevel.ERROR, nameof(Write), $"Data not write un file {filePath}, {e.Message}");
            }
            return false;
        }

        /// <summary>
        /// Read data from a file.
        /// </summary>
        /// <param name="filePath">File path</param>
        /// <returns>Content</returns>
        public static string? Read(string filePath)
        {
            try
            {
                string content = System.IO.File.ReadAllText(filePath);
                _logger.Log(LoggingLevel.DEBUG, nameof(Read), $"Data read from file {filePath} successfully");
                return content;
            }
            catch (Exception e)
            {
                _logger.Log(LoggingLevel.ERROR, nameof(Read), $"Data not read from file {filePath}, {e.Message}");
            }
            return null;
        }

        /// <summary>
        /// Read data from a file same is used by an other application.
        /// </summary>
        /// <param name="filePath">File path</param>
        /// <returns>Content</returns>
        public static string? ReadIfRestricted(string filePath)
        {
            try
            {
                // The stream and the reader must be released: the file belongs to another application (the lockfile of the League Client)
                using var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                using var reader = new StreamReader(fileStream);
                string? content = reader.ReadLine();
                _logger.Log(LoggingLevel.DEBUG, nameof(ReadIfRestricted), $"Data read from file {filePath} successfully");
                return content;
            }
            catch (Exception e)
            {
                _logger.Log(LoggingLevel.ERROR, nameof(ReadIfRestricted), $"Data not read from file {filePath}, {e.Message}");
            }
            return null;
        }

        /// <summary>
        /// Check if a file exist.
        /// </summary>
        /// <param name="filePath">File path</param>
        /// <returns>True if file exist</returns>
        public static bool Exist(string filePath)
        {
            try
            {
                if (System.IO.File.Exists(filePath))
                {
                    _logger.Log(LoggingLevel.DEBUG, nameof(Exist), $"File {filePath} exist");
                    return true;
                }
                _logger.Log(LoggingLevel.DEBUG, nameof(Exist), $"File {filePath} not exist");
            }
            catch (Exception e)
            {
                _logger.Log(LoggingLevel.ERROR, nameof(Exist), $"File {filePath} not exist, {e.Message}");
            }
            return false;
        }

        /// <summary>
        /// Copy a file and return the destination file path.
        /// </summary>
        /// <param name="sourceFile"></param>
        /// <param name="destFile"></param>
        /// <param name="overwrite"></param>
        /// <returns></returns>
        public static string Copy(string sourceFile, string destFile, bool overwrite = false)
        {
            try
            {
                System.IO.File.Copy(sourceFile, destFile, overwrite);
                _logger.Log(LoggingLevel.DEBUG, nameof(Copy), $"File {sourceFile} copy to {destFile}");
                return destFile;
            }
            catch (Exception e)
            {
                _logger.Log(LoggingLevel.ERROR, nameof(Copy), $"File {sourceFile} not copy to {destFile}, {e.Message}");
                return "";
            }
        }
    }
}
