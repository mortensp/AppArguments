using System.Diagnostics;
using System.Text;

namespace AppArguments
{
    /// <summary>
    /// This class is responsible for parsing and validating command-line arguments. 
    /// It supports both named arguments (e.g., --name:value) and flags (e.g., --debug). 
    /// The class also provides a mechanism to display help information when requested or 
    /// when invalid arguments are detected. Valid arguments and required arguments can be 
    /// defined, and the class will ensure that all provided arguments meet the specified criteria.   
    /// </summary>
    public static class Arguments
    {
        private static string[]                     _args;
        private static ArgumentMap _validArguments;
        private static string[]                     _requiredArgs;
        private static Action<string, bool>         _showHelp;

        public static string                     ExecutionPath { get; private set; }
        public static bool                       DebugMode     { get; private set; }
        public static Dictionary<string, string> Values        { get; private set; }
        /// <summary>
        /// Parses command-line arguments, validates them against the provided argument map 
        /// and required arguments, and sets up help display behavior.
        /// </summary>
        /// <remarks>This method processes the current process's command-line arguments, populates the
        /// argument values, and enforces required argument constraints. If help arguments are detected, 
        /// the provided callback is used to display help information. Argument keys are treated case-insensitively.
        /// The method should be called before accessing parsed argument values.
        /// </remarks>
        /// <param name="validArguments">An ArgumentMap containing the definitions and validation rules for supported command-line arguments.</param>
        /// <param name="requiredArgs">An array of argument names that must be present for successful parsing. Each name should correspond to a
        /// valid argument key.</param>
        /// <param name="showHelp">A callback invoked to display help information. The first parameter is the help text to display; the second
        /// indicates whether to show detailed help.</param>
        public static void Parse( ArgumentMap validArguments
                                , string[] requiredArgs
                                , Action<string, bool> showHelp)
        {
            _validArguments = validArguments;
            _requiredArgs   = requiredArgs;
            _showHelp       = showHelp;
            //
            _args  = Environment.GetCommandLineArgs();
            Values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            ExecutionPath = _args.FirstOrDefault();

            foreach (var input in _args.Skip(1))
            {
                var arg = input.ToLowerInvariant();

                if (arg == "--help" || arg == "/?" || arg == "-h")
                {
                    Values["help"] = "true";
                    continue;
                }

                var parts = input.Split(':', 2);

                if (parts.Length == 2)
                {
                    var key     = parts[0].Trim().ToLowerInvariant();
                    var value   = parts[1].Trim();
                    Values[key] = value;
                }
                else
                    Values[arg] = "true"; // arg;
            }

            foreach (var key in Values.Keys.ToList())
                if (string.IsNullOrEmpty(Values[key]))
                    Values[key] = "true";

            ValidateArguments();

            DebugMode = Values.Lookup("debug", "false") == "true";
        }

        private static void ValidateArguments()
        {
            if (Values.ContainsKey("help"))
            {
                _showHelp("", true);
                Environment.Exit(0);
            }

            var sb       = new StringBuilder();
            var notValid = Values.Keys.Skip(1).Where(a => !_validArguments.ContainsKey(a)).ToList();

            if (notValid.Any())
            {
                sb.Append("Error: Invalid parameters:");

                foreach (var n in notValid)
                {
                    var value = Values.Lookup(n);
                    sb.Append($"\n   {n}:{value}");
                }

                sb.Append("\n\rUse --help to get the help screen.");

                _showHelp(sb.ToString(), true);
                Environment.Exit(1);
            }

            var missing = _requiredArgs.Where(r => !Values.ContainsKey(r)).ToList();

            if (missing.Any())
            {
                sb.Append("Error: Missing parameters:");

                foreach (var m in missing)
                    sb.Append($"\n   {m}");

                sb.Append($"\n\rUse --help to get the help screen.");

                _showHelp(sb.ToString(), true);
            }

            foreach (var arg in Values.Skip(1))
            {
                if (_validArguments.TryGetValue(arg.Key, out ArgumentValues argument)
                && argument.ValidValues?.Length > 0)
                {
                    if (argument.ValidValues.Contains(arg.Value))
                    {
                        if (!argument.AllowMixedCase)
                            Values[arg.Key] = arg.Value.ToLowerInvariant();
                    }
                    else
                    {
                        sb.Append($"Invalid parameter '{arg.Key}: {arg.Value}'\n\n");
                        sb.Append($"Valid values:");

                        foreach (var v in _validArguments[arg.Key].ValidValues)
                            sb.Append($"\n   {v}");

                        sb.Append($"\n\rUse --help to get the help screen.");

                        _showHelp(sb.ToString(), true);
                    }
                }
            }
        }
    }
}
