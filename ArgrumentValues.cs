namespace AppArguments;

/// <summary>
/// Repesents the valid values for a command-line argument, along with an option to allow mixed-case input.
/// </summary>
public struct ArgumentValues
{
    internal string[] ValidValues    { get; set; }
    internal bool     AllowMixedCase { get; set; }
    /// <summary>
    /// Initializes a new instance of the ArgrumentValues struct with the specified
    /// valid values. Values and keys are treated as case-insensitively.
    /// </summary>
    /// <param name="validValues"></param>
    public ArgumentValues(params string[] validValues)
    {
        ValidValues    = validValues;
        AllowMixedCase = false;

    }

    /// <summary>
    /// Initializes a new instance of the ArgrumentValues class with the specified
    /// case sensitivity and valid values.
    /// </summary>
    /// <param name="allowMixedcase">true to allow mixed case value comparisons; otherwise, false. When false, value comparisons are
    /// case-insensitive.</param>
    /// <param name="validValues">An array of strings representing the set of valid values. Cannot be null.</param>
    public ArgumentValues(bool allowMixedcase, params string[] validValues)
    {
        ValidValues    = validValues;
        AllowMixedCase = allowMixedcase;
    }
}
