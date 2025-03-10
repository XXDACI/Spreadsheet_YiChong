// <copyright file="Formula_PS2.cs" company="UofU-CS3500">
// Copyright (c) 2024 UofU-CS3500. All rights reserved.
// </copyright>
// <summary>
//   <para>
//     This code is provides to start your assignment.  It was written
//     by Profs Joe, Danny, and Jim.  You should keep this attribution
//     at the top of your code where you have your header comment, along
//     with the other required information.
//   </para>
//   <para>
//     You should remove/add/adjust comments in your file as appropriate
//     to represent your work and any changes you make.
//   </para>
// </summary>


namespace CS3500.Formula;

using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Numerics;
using System.Reflection.Metadata.Ecma335;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

/// <summary>
///   <para>
///     This class represents formulas written in standard infix notation using standard precedence
///     rules.  The allowed symbols are non-negative numbers written using double-precision
///     floating-point syntax; variables that consist of one ore more letters followed by
///     one or more numbers; parentheses; and the four operator symbols +, -, *, and /.
///   </para>
///   <para>
///     Spaces are significant only insofar that they delimit tokens.  For example, "xy" is
///     a single variable, "x y" consists of two variables "x" and y; "x23" is a single variable;
///     and "x 23" consists of a variable "x" and a number "23".  Otherwise, spaces are to be removed.
///   </para>
///   <para>
///     For Assignment Two, you are to implement the following functionality:
///   </para>
///   <list type="bullet">
///     <item>
///        Formula Constructor which checks the syntax of a formula.
///     </item>
///     <item>
///        Get Variables
///     </item>
///     <item>
///        ToString
///     </item>
///   </list>
/// </summary>
public class Formula
{
    /// <summary>
    ///   All variables are letters followed by numbers.  
    ///   This pattern represents valid variable name strings.
    /// </summary>
    private const string VariableRegExPattern = @"[a-zA-Z]+\d+";

    /// <summary>
    /// Regex pattern for valid mathematical operators: +, -, *, /.
    /// </summary>
    private const string OperatorRegExPattern = @"[\+\-*/]";

    /// <summary>
    /// Regex pattern for valid numbers, including integers, decimals, and scientific notation.
    /// </summary>
    private const string DoubleRegExPattern = @"(?:\d+\.\d*|\d*\.\d+|\d+)(?:[eE][\+-]?\d+)?";

    /// <summary>
    /// Stores the formula as a standardized string (uppercase variables, formatted numbers).
    /// </summary>
    private string formulaToString;

    /// <summary>
    /// Stores the formula as a standardized stacks (uppercase variables, formatted numbers).
    /// </summary>
    private List<string> formulaToSet;

    /// <summary>
    /// Stack used for computing hash values of the formula.
    /// </summary>
    private Stack<string> hashstack;

    /// <summary>
    /// Set of unique variable names in the formula (stored in uppercase).
    /// </summary>
    private ISet<string> variables;

    /// <summary>
    ///   Initializes a new instance of the <see cref="Formula"/> class.
    ///   <para>
    ///     Creates a Formula from a string that consists of an infix expression written as
    ///     described in the class comment.  If the expression is syntactically incorrect,
    ///     throws a FormulaFormatException with an explanatory Message.  See the assignment
    ///     specifications for the syntax rules you are to implement.
    ///   </para>
    ///   <para>
    ///     Non Exhaustive Example Errors:
    ///   </para>
    ///   <list type="bullet">
    ///     <item>
    ///        Invalid variable name, e.g., x, x1x  (Note: x1 is valid, but would be normalized to X1)
    ///     </item>
    ///     <item>
    ///        Empty formula, e.g., string.Empty
    ///     </item>
    ///     <item>
    ///        Mismatched Parentheses, e.g., "(("
    ///     </item>
    ///     <item>
    ///        Invalid Following Rule, e.g., "2x+5"
    ///     </item>
    ///   </list>
    /// </summary>
    /// <param name="formula"> The string representation of the formula to be created.</param>
    public Formula(string formula)
    {
        hashstack = new Stack<string>();    

        List<string> tokens = GetTokens(formula);

        Rule1__OneTokenRule__Helper(tokens);
        int openParenthesesCOunt = 0;
        int closeParenthesesCOunt = 0;

        Rule5__FirstTokenRule__Helper(tokens[0]);

        Rule6__LastTokenRule__Helper(tokens[tokens.Count() - 1]);

        string prevToken = "";

        formulaToString = "";

        formulaToSet = GetTokens(formula);

        variables = new HashSet<string>();

        for (int i = 0; i < tokens.Count; i++)
        {
            string token = tokens[i];
            

            Rule2__ValidToken__Helper(token);

            if (token == "(")
                openParenthesesCOunt++;

            if (token == ")")
                closeParenthesesCOunt++;

            if (openParenthesesCOunt < closeParenthesesCOunt)
            {
                throw new FormulaFormatException("Rule 3 Closing Parentheses Rule");
            }

            Rule7__ParenthesisOrOperatorFollowingRule__Helper(token, prevToken);

            Rule8__ExtraFollowingRule__Helper(token, prevToken);

            prevToken = token;
        }

        if (openParenthesesCOunt != closeParenthesesCOunt)
        {
            throw new FormulaFormatException("Rule 4 Balanced Parentheses Rule");
        }


    }

    /// <summary>
    ///   Ensures that the formula has at least one token.
    /// </summary>
    /// <param name="tokens">List of tokens in the formula.</param>
    private void Rule1__OneTokenRule__Helper(List<string> tokens)
    {
        if (tokens.Count == 0)
        {
            throw new FormulaFormatException("Rule 1 One Token Rule");
        }
    }

    /// <summary>
    ///   Validates if a token is either a variable, operator, number, or parenthesis.
    /// </summary>
    /// <param name="token">The token to validate.</param>
    private void Rule2__ValidToken__Helper(string token)
    {
        if (IsVar(token))
        {
            formulaToString += token.ToUpper();
            variables.Add(token.ToUpper());
            hashstack.Push(token);
        }
        else if (IsOp(token)||token == "("|| token == ")")
        {
            formulaToString += token;
        }
        else if (IsDoub(token))
        {
            double temp = Double.Parse(token);
            formulaToString += temp.ToString();
            hashstack.Push(token);
        }
        else
        {
            throw new FormulaFormatException("Rule 2 Valid Tokens");
        }
    }

    /// <summary>
    ///   Validates the first token of the formula.
    /// </summary>
    /// <param name="token">The first token.</param>
    private void Rule5__FirstTokenRule__Helper(string token)
    {
        if (!IsVar(token) && !IsDoub(token) && token != "(")
        {
            throw new FormulaFormatException("Rule 5 First Token Rule");
        }
    }

    /// <summary>
    ///   Validates the last token of the formula.
    /// </summary>
    /// <param name="token">The last token.</param>
    private void Rule6__LastTokenRule__Helper(string token)
    {
        if (!IsVar(token) && !IsDoub(token) && token != ")")
        {
            throw new FormulaFormatException("Rule 6 Last Token Rule");
        }
    }

    /// <summary>
    ///   Ensures proper tokens follow parentheses or operators.
    /// </summary>
    /// <param name="token">The current token.</param>
    /// <param name="prevToken">The previous token.</param>
    private void Rule7__ParenthesisOrOperatorFollowingRule__Helper(string token, string prevToken)
    {
        if (IsVar(token) || IsDoub(token) || token == "(")
        {
            if (!IsOp(prevToken) && prevToken != "(" && prevToken != "")
            {
                throw new FormulaFormatException("Rule 7 Parenthesis / Operator Following Rule");
            }
        }
    }

    /// <summary>
    ///   Ensures proper tokens precede operators or closing parentheses.
    /// </summary>
    /// <param name="token">The current token.</param>
    /// <param name="prevToken">The previous token.</param>
    private void Rule8__ExtraFollowingRule__Helper(string token, string prevToken)
    {
        if (IsOp(token) || token == ")")
        {
            if (!IsVar(prevToken) && !IsDoub(prevToken) && prevToken != ")")
            {
                throw new FormulaFormatException("Rule 8 Extra Following Rule");
            }
        }
    }

    /// <summary>
    ///   <para>
    ///     Returns a set of all the variables in the formula.
    ///   </para>
    ///   <remarks>
    ///     Important: no variable may appear more than once in the returned set, even
    ///     if it is used more than once in the Formula.
    ///     Variables should be returned in canonical form, having all letters converted
    ///     to uppercase.
    ///   </remarks>
    ///   <list type="bullet">
    ///     <item>new("x1+y1*z1").GetVariables() should return a set containing "X1", "Y1", and "Z1".</item>
    ///     <item>new("x1+X1"   ).GetVariables() should return a set containing "X1".</item>
    ///   </list>
    /// </summary>
    /// <returns> the set of variables (string names) representing the variables referenced by the formula. </returns>
    public ISet<string> GetVariables()
    {
        return variables;
    }

    /// <summary>
    ///   <para>
    ///     Returns a string representation of a canonical form of the formula.
    ///   </para>
    ///   <para>
    ///     The string will contain no spaces.
    ///   </para>
    ///   <para>
    ///     If the string is passed to the Formula constructor, the new Formula f 
    ///     will be such that this.ToString() == f.ToString().
    ///   </para>
    ///   <para>
    ///     All of the variables in the string will be normalized.  This
    ///     means capital letters.
    ///   </para>
    ///   <para>
    ///       For example:
    ///   </para>
    ///   <code>
    ///       new("x1 + y1").ToString() should return "X1+Y1"
    ///       new("X1 + 5.0000").ToString() should return "X1+5".
    ///   </code>
    ///   <para>
    ///     This code should execute in O(1) time.
    ///   <para>
    /// </summary>
    /// <returns>
    ///   A canonical version (string) of the formula. All "equal" formulas
    ///   should have the same value here.
    /// </returns>
    public override string ToString()
    {
        return formulaToString;
    }

    /// <summary>
    ///   Reports whether "token" is a variable.  It must be one or more letters
    ///   followed by one or more numbers.
    /// </summary>
    /// <param name="token"> A token that may be a variable. </param>
    /// <returns> true if the string matches the requirements, e.g., A1 or a1. </returns>
    private static bool IsVar(string token)
    {
        // notice the use of ^ and $ to denote that the entire string being matched is just the variable
        string standaloneVarPattern = $"^{VariableRegExPattern}$";
        return Regex.IsMatch(token, standaloneVarPattern);
    }

    /// <summary>
    ///   Reports whether "token" is a operator.  It must be one or more letters
    ///   followed by one or more numbers.
    /// </summary>
    /// <param name="token"> A token that may be a operator. </param>
    /// <returns> true if the string matches the requirements, e.g., + - * /. </returns>
    private static bool IsOp(string token)
    {
        // notice the use of ^ and $ to denote that the entire string being matched is just the variable
        string standaloneOpPattern = $"^{OperatorRegExPattern}$";
        return Regex.IsMatch(token, standaloneOpPattern);
    }

    /// <summary>
    ///   Reports whether "token" is a double, a interger, or a exponent.  It must be one or more letters
    ///   followed by one or more numbers.
    /// </summary>
    /// <param name="token"> A token that may be a double, a interger, or a exponent. </param>
    /// <returns> true if the string matches the requirements, e.g., 1 1.2 1E2. </returns>
    private static bool IsDoub(string token)
    {
        // notice the use of ^ and $ to denote that the entire string being matched is just the variable
        string standaloneDoubPattern = $"^{DoubleRegExPattern}$";
        return Regex.IsMatch(token, standaloneDoubPattern);
    }

    /// <summary>
    ///   <para>
    ///     Reports whether f1 == f2, using the notion of equality from the <see cref="Equals"/> method.
    ///   </para>
    /// </summary>
    /// <param name="f1"> The first of two formula objects. </param>
    /// <param name="f2"> The second of two formula objects. </param>
    /// <returns> true if the two formulas are the same.</returns>
    public static bool operator ==(Formula f1, Formula f2)
    {
        return f1.Equals(f2);
    }

    /// <summary>
    ///   <para>
    ///     Reports whether f1 != f2, using the notion of equality from the <see cref="Equals"/> method.
    ///   </para>
    /// </summary>
    /// <param name="f1"> The first of two formula objects. </param>
    /// <param name="f2"> The second of two formula objects. </param>
    /// <returns> true if the two formulas are not equal to each other.</returns>
    public static bool operator !=(Formula f1, Formula f2)
    {
        return !f1.Equals(f2);
    }

    /// <summary>
    ///   <para>
    ///     Determines if two formula objects represent the same formula.
    ///   </para>
    ///   <para>
    ///     By definition, if the parameter is null or does not reference 
    ///     a Formula Object then return false.
    ///   </para>
    ///   <para>
    ///     Two Formulas are considered equal if their canonical string representations
    ///     (as defined by ToString) are equal.  
    ///   </para>
    /// </summary>
    /// <param name="obj"> The other object.</param>
    /// <returns>
    ///   True if the two objects represent the same formula.
    /// </returns>
    public override bool Equals(object? obj)
    {
        if (obj == null || !(obj is Formula)) return false;

        Formula other = (Formula)obj;
        return this.formulaToString == other.formulaToString;
    }

    /// <summary>
    ///   <para>
    ///     Evaluates this Formula, using the lookup delegate to determine the values of
    ///     variables.
    ///   </para>
    ///   <remarks>
    ///     When the lookup method is called, it will always be passed a normalized (capitalized)
    ///     variable name.  The lookup method will throw an ArgumentException if there is
    ///     not a definition for that variable token.
    ///   </remarks>
    ///   <para>
    ///     If no undefined variables or divisions by zero are encountered when evaluating
    ///     this Formula, the numeric value of the formula is returned.  Otherwise, a 
    ///     FormulaError is returned (with a meaningful explanation as the Reason property).
    ///   </para>
    ///   <para>
    ///     This method should never throw an exception.
    ///   </para>
    /// </summary>
    /// <param name="lookup">
    ///   <para>
    ///     ation (otherwise).  This method will expect 
    ///     variable names to be normalized.
    ///   </para>
    /// </param>
    /// <returns> Either a double or a FormulaError, based on evaluating the formula.</returns>
    public object Evaluate(Lookup lookup)
    {
        Stack<double> value = new Stack<double>();
        Stack<string> op    = new Stack<string>();

        foreach (string token in formulaToSet)
        {
            double number;

            if (double.TryParse(token, out number))
            {
                if (op.Count > 0 && (op.Peek() == "*" || op.Peek() == "/"))
                {
                    double numpop = (double) value.Pop();
                    string oppop  = op.Pop();

                    if (number == 0 && oppop == "/")
                    {
                        return new FormulaError("Divide by 0");
                    }

                    value.Push(oppop.Equals("*") ? numpop * number : numpop / number);
                }
                else
                {
                    value.Push(number);
                }
            }
            else if (IsVar(token))
            {
                try
                {
                    number = lookup(token.ToUpper());
                }
                catch (ArgumentException)
                {
                    return new FormulaError("undefined variable");
                }

                if (op.Count > 0 && (op.Peek() == "*" || op.Peek() == "/"))
                {
                    string oppop = op.Pop();

                    if (number == 0.0 && oppop == "/")
                    {
                        return new FormulaError("Divide by 0");
                    }

                    value.Push(oppop.Equals("*") ? value.Pop() * number : value.Pop() / (double)number);
                }
                else
                {
                    value.Push(number);
                }
            }
            else if (token == "+" || token == "-")
            {
                if (op.Count > 0 && (op.Peek() == "+" || op.Peek() == "-"))
                {
                    double number1 = value.Pop();
                    double number2 = value.Pop();
                    value.Push(op.Pop().Equals("+") ? number1 + number2 : number2 - number1);
                }
                op.Push(token);
            }
            else if (token == "*" || token == "/" || token == "(")
            {
                op.Push(token);
            } 
            else if (token == ")")
            {

                
                if (op.Count > 1 && (op.Peek() == "+" || op.Peek() == "-"))
                {
                    double number1 = value.Pop();
                    double number2 = value.Pop();
                    value.Push(op.Pop().Equals("+") ? number1 + number2 : number2 - number1);
                }
                
                op.Pop();
                
                if (op.Count > 0 && (op.Peek() == "*" || op.Peek() == "/"))
                {
                    double numpop1 = (double)value.Pop();
                    double numpop2 = (double)value.Pop();
                    string oppop = op.Pop();

                    if (numpop1 == 0 && oppop == "/")
                    {
                        return new FormulaError("Divide by 0");
                    }

                    value.Push(oppop.Equals("*") ? numpop2 * numpop1 : numpop2 / numpop1);
                }
            }
        }
        
        if (op.Count == 1 && value.Count == 2)
        {
            double number1 = value.Pop();
            double number2 = value.Pop();
            return (op.Pop().Equals("+") ? number1 + number2 : number2 - number1);
        }

        return value.Pop();

    }

    /// <summary>
    ///   <para>
    ///     Returns a hash code for this Formula.  If f1.Equals(f2), then it must be the
    ///     case that f1.GetHashCode() == f2.GetHashCode().  Ideally, the probability that two
    ///     randomly-generated unequal Formulas have the same hash code should be extremely small.
    ///   </para>
    /// </summary>
    /// <returns> The hashcode for the object. </returns>
    public override int GetHashCode()
    {
        int count = 1;
        double hash = 0;

        while (hashstack.Count != 0)
        {
            if (double.TryParse(hashstack.Peek(), out double number))
            {
                hashstack.Pop();
                hash = hash + number * count;
            }
            else 
            {
                Match match = Regex.Match(hashstack.Pop(), @"([a-zA-Z]+)(\d+)");

                string letters = (match.Groups[1].Value).ToUpper();
                int numbers = int.Parse(match.Groups[2].Value);

                int result = 0;
                foreach (char c in letters)
                {
                    result = result * 26 + (c - 'A' + 1);
                }
                hash = hash + (result + number) / 3;
            }
            count++;

        }

        return (int)hash;
    }

    /// <summary>
    ///   <para>
    ///     Given an expression, enumerates the tokens that compose it.
    ///   </para>
    ///   <para>
    ///     Tokens returned are:
    ///   </para>
    ///   <list type="bullet">
    ///     <item>left paren</item>
    ///     <item>right paren</item>
    ///     <item>one of the four operator symbols</item>
    ///     <item>a string consisting of one or more letters followed by one or more numbers</item>
    ///     <item>a double literal</item>
    ///     <item>and anything that doesn't match one of the above patterns</item>
    ///   </list>
    ///   <para>
    ///     There are no empty tokens; white space is ignored (except to separate other tokens).
    ///   </para>
    /// </summary>
    /// <param name="formula"> A string representing an infix formula such as 1*B1/3.0. </param>
    /// <returns> The ordered list of tokens in the formula. </returns>
    private static List<string> GetTokens(string formula)
    {
        List<string> results = [];

        string lpPattern = @"\(";
        string rpPattern = @"\)";
        string opPattern = @"[\+\-*/]";
        string doublePattern = @"(?:\d+\.\d*|\d*\.\d+|\d+)(?:[eE][\+-]?\d+)?";
        string spacePattern = @"\s+";

        // Overall pattern
        string pattern = string.Format(
                                        "({0}) | ({1}) | ({2}) | ({3}) | ({4}) | ({5})",
                                        lpPattern,
                                        rpPattern,
                                        opPattern,
                                        VariableRegExPattern,
                                        doublePattern,
                                        spacePattern);

        // Enumerate matching tokens that don't consist solely of white space.
        foreach (string s in Regex.Split(formula, pattern, RegexOptions.IgnorePatternWhitespace))
        {
            if (!Regex.IsMatch(s, @"^\s*$", RegexOptions.Singleline))
            {
                results.Add(s);
            }
        }

        return results;
    }
}


/// <summary>
///   Used to report syntax errors in the argument to the Formula constructor.
/// </summary>
public class FormulaFormatException : Exception
{
    /// <summary>
    ///   Initializes a new instance of the <see cref="FormulaFormatException"/> class.
    ///   <para>
    ///      Constructs a FormulaFormatException containing the explanatory message.
    ///   </para>
    /// </summary>
    /// <param name="message"> A developer defined message describing why the exception occured.</param>
    public FormulaFormatException(string message)
        : base(message)
    {
        // All this does is call the base constructor. No extra code needed.
    }
}

/// <summary>
///   Any method meeting this type signature can be used for
///   looking up the value of a variable.
/// </summary>
/// <exception cref="ArgumentException">
///   If a variable name is provided that is not recognized by the implementing method,
///   then the method should throw an ArgumentException.
/// </exception>
/// <param name="variableName">
///   The name of the variable (e.g., "A1") to lookup.
/// </param>
/// <returns> The value of the given variable (if one exists). </returns>
public delegate double Lookup(string variableName);

/// <summary>
/// Used as a possible return value of the Formula.Evaluate method.
/// </summary>
public class FormulaError
{
    /// <summary>
    ///   Initializes a new instance of the <see cref="FormulaError"/> class.
    ///   <para>
    ///     Constructs a FormulaError containing the explanatory reason.
    ///   </para>
    /// </summary>
    /// <param name="message"> Contains a message for why the error occurred.</param>
    public FormulaError(string message)
    {
        Reason = message;
    }

    /// <summary>
    ///  Gets the reason why this FormulaError was created.
    /// </summary>
    public string Reason { get; private set; }
}
