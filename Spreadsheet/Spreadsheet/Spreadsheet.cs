// <copyright file="Spreadsheet.cs" company="UofU-CS3500">
// Copyright (c) 2024 UofU-CS3500. All rights reserved.
// </copyright>

// Written by Joe Zachary for CS 3500, September 2013
// Update by Profs Kopta and de St. Germain, Fall 2021, Fall 2024
//     - Updated return types
//     - Updated documentation
using CS3500.Formula;

namespace CS3500.Spreadsheet;

using CS3500.Formula;
using CS3500.DependencyGraph;
using System.Text.RegularExpressions;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Xml.Linq;
using System.Drawing;
using System.Text.Json;
using System.Net.Mail;

/// <summary>
///   <para>
///     Thrown to indicate that a change to a cell will cause a circular dependency.
///   </para>
/// </summary>
public class CircularException : Exception
{
}

/// <summary>
///   <para>
///     Thrown to indicate that a name parameter was invalid.
///   </para>
/// </summary>
public class InvalidNameException : Exception
{
}

/// <summary>
///   <para>
///     An Spreadsheet object represents the state of a simple spreadsheet.  A
///     spreadsheet represents an infinite number of named cells.
///   </para>
/// <para>
///     Valid Cell Names: A string is a valid cell name if and only if it is one or
///     more letters followed by one or more numbers, e.g., A5, BC27.
/// </para>
/// <para>
///    Cell names are case insensitive, so "x1" and "X1" are the same cell name.
///    Your code should normalize (uppercased) any stored name but accept either.
/// </para>
/// <para>
///     A spreadsheet represents a cell corresponding to every possible cell name.  (This
///     means that a spreadsheet contains an infinite number of cells.)  In addition to
///     a name, each cell has a contents and a value.  The distinction is important.
/// </para>
/// <para>
///     The <b>contents</b> of a cell can be (1) a string, (2) a double, or (3) a Formula.
///     If the contents of a cell is set to the empty string, the cell is considered empty.
/// </para>
/// <para>
///     By analogy, the contents of a cell in Excel is what is displayed on
///     the editing line when the cell is selected.
/// </para>
/// <para>
///     In a new spreadsheet, the contents of every cell is the empty string. Note:
///     this is by definition (it is IMPLIED, not stored).
/// </para>
/// <para>
///     The <b>value</b> of a cell can be (1) a string, (2) a double, or (3) a FormulaError.
///     (By analogy, the value of an Excel cell is what is displayed in that cell's position
///     in the grid.) We are not concerned with cell values yet, only with their contents,
///     but for context:
/// </para>
/// <list type="number">
///   <item>If a cell's contents is a string, its value is that string.</item>
///   <item>If a cell's contents is a double, its value is that double.</item>
///   <item>
///     <para>
///       If a cell's contents is a Formula, its value is either a double or a FormulaError,
///       as reported by the Evaluate method of the Formula class.  For this assignment,
///       you are not dealing with values yet.
///     </para>
///   </item>
/// </list>
/// <para>
///     Spreadsheets are never allowed to contain a combination of Formulas that establish
///     a circular dependency.  A circular dependency exists when a cell depends on itself,
///     either directly or indirectly.
///     For example, suppose that A1 contains B1*2, B1 contains C1*2, and C1 contains A1*2.
///     A1 depends on B1, which depends on C1, which depends on A1.  That's a circular
///     dependency.
/// </para>
/// </summary>
public class Spreadsheet
{
    //get access of dependencyGraph
    private DependencyGraph dependencyGraph;

    // a dictionary to store each cell name as well as cell contents
    // Only non-empty cell would be stored
    private Dictionary<string, object> cells;


    /// <summary>
    /// spreadsheet constructor 
    /// </summary>
    public Spreadsheet() 
    { 
        this.cells = new Dictionary<string, object>();
        this.dependencyGraph = new DependencyGraph();
    }

    /// <summary>
    ///   Provides a copy of the normalized names of all of the cells in the spreadsheet
    ///   that contain information (i.e., non-empty cells).
    /// </summary>
    /// <returns>
    ///   A set of the names of all the non-empty cells in the spreadsheet.
    /// </returns>
    /// 
    private void IsValidName(string name) 
    {
        string normalizedName = name.ToUpper();
        if (!Regex.IsMatch(normalizedName, @"^[A-Z]+[0-9]+$"))
        {
            throw new InvalidNameException();
        }
    }

    /// <summary>
    ///   Returns a set containing the names of all non-empty cells in the spreadsheet.
    ///   A cell is considered non-empty if it has been assigned a value, formula, or string.
    /// </summary>
    /// <returns>
    ///   A set of strings representing the names of all non-empty cells.
    ///   If there are no non-empty cells, an empty set is returned.
    /// </returns>
    /// <remarks>
    ///   This method creates a new HashSet containing the keys from the internal dictionary `cells`,
    ///   which stores all non-empty cells and their contents.
    /// </remarks>
    public ISet<string> GetNamesOfAllNonemptyCells()
    {
        
        return new HashSet<string>(this.cells.Keys);
    }

    /// <summary>
    ///   Returns the contents (as opposed to the value) of the named cell.
    /// </summary>
    ///
    /// <exception cref="InvalidNameException">
    ///   Thrown if the name is invalid.
    /// </exception>
    ///
    /// <param name="name">The name of the spreadsheet cell to query. </param>
    /// <returns>
    ///   The contents as either a string, a double, or a Formula.
    ///   See the class header summary.
    /// </returns>
    public object GetCellContents(string name)
    {
        IsValidName(name);
        if (!cells.ContainsKey(name)) 
        {
            return "";
        }
        return this.cells[name];
    }

    /// <summary>
    ///  Set the contents of the named cell to the given number.
    /// </summary>
    ///
    /// <exception cref="InvalidNameException">
    ///   If the name is invalid, throw an InvalidNameException.
    /// </exception>
    ///
    /// <param name="name"> The name of the cell. </param>
    /// <param name="number"> The new contents of the cell. </param>
    /// <returns>
    ///   <para>
    ///     This method returns an ordered list consisting of the passed in name
    ///     followed by the names of all other cells whose value depends, directly
    ///     or indirectly, on the named cell.
    ///   </para>
    ///   <para>
    ///     The order must correspond to a valid dependency ordering for recomputing
    ///     all of the cells, i.e., if you re-evaluate each cells in the order of the list,
    ///     the overall spreadsheet will be correctly updated.
    ///   </para>
    ///   <para>
    ///     For example, if name is A1, B1 contains A1*2, and C1 contains B1+A1, the
    ///     list [A1, B1, C1] is returned, i.e., A1 was changed, so then A1 must be
    ///     evaluated, followed by B1, followed by C1.
    ///   </para>
    /// </returns>
    private IList<string> SetCellContents(string name, double number)
    {
        IsValidName(name);

        removeHelper(name);

        addOrReplaceHelper(name, number);
        
        return this.GetCellsToRecalculate(name).ToList();
    }

    /// <summary>
    ///   The contents of the named cell ntbecomes the given text.
    /// </summary>
    ///
    /// <exception cref="InvalidNameException">
    ///   If the name is invalid, throw an InvalidNameException.
    /// </exception>
    /// <param name="name"> The name of the cell. </param>
    /// <param name="text"> The new contents of the cell. </param>
    /// <returns>
    ///   The same list as defined in <see cref="SetCellContents(string, double)"/>.
    /// </returns>
    private IList<string> SetCellContents(string name, string text)
    {
        IsValidName(name);

        removeHelper(name);

        if (text.Length == 0)
        {
            if (this.cells.ContainsKey(name))
            {
                this.cells.Remove(name);
            }
        }
        else
        {
            addOrReplaceHelper(name, text);
        }

        return this.GetCellsToRecalculate(name).ToList();
    }

    /// <summary>
    ///   Set the contents of the named cell to the given formula.
    /// </summary>
    /// <exception cref="InvalidNameException">
    ///   If the name is invalid, throw an InvalidNameException.
    /// </exception>
    /// <exception cref="CircularException">
    ///   <para>
    ///     If changing the contents of the named cell to be the formula would
    ///     cause a circular dependency, throw a CircularException, and no
    ///     change is made to the spreadsheet.
    ///   </para>
    /// </exception>
    /// <param name="name"> The name of the cell. </param>
    /// <param name="formula"> The new contents of the cell. </param>
    /// <returns>
    ///   The same list as defined in <see cref="SetCellContents(string, double)"/>.
    /// </returns>
    private IList<string> SetCellContents(string name, Formula formula)
    {
        IsValidName(name);

        removeHelper(name);

        object value = "";
        bool existed = false;
        if (cells.ContainsKey(name)) {
            value = cells[name];
            existed = true;
        }

        foreach (var variable in formula.GetVariables())
        {
            this.dependencyGraph.AddDependency(variable,name);
        }

        addOrReplaceHelper (name, formula);
        try
        {
            return this.GetCellsToRecalculate(name).ToList();
        }
        catch (CircularException) {
            if (existed) {
                cells[name] = value;
            }
                
            else
            {
                cells.Remove(name);
            }
            throw;
        }
        
    }

    /// <summary>
    ///   <para>
    ///     Return the value of the named cell, as defined by
    ///     <see cref="GetCellValue(string)"/>.
    ///   </para>
    /// </summary>
    /// <param name="name"> The cell in question. </param>
    /// <returns>
    ///   <see cref="GetCellValue(string)"/>
    /// </returns>
    /// <exception cref="InvalidNameException">
    ///   If the provided name is invalid, throws an InvalidNameException.
    /// </exception>
    public object this[string name]
    {

        get 
        {
            IsValidName(name);
            return GetCellValue(name);
        }

    }


    /// <summary>
    /// True if this spreadsheet has been changed since it was 
    /// created or saved (whichever happened most recently),
    /// False otherwise.
    /// </summary>
    public bool Changed { get; private set; }


    /// <summary>
    /// Constructs a spreadsheet using the saved data in the file refered to by
    /// the given filename. 
    /// <see cref="Save(string)"/>
    /// </summary>
    /// <exception cref="SpreadsheetReadWriteException">
    ///   Thrown if the file can not be loaded into a spreadsheet for any reason
    /// </exception>
    /// <param name="filename">The path to the file containing the spreadsheet to load</param>
    public Spreadsheet(string filename)
    {
        this.dependencyGraph = new DependencyGraph();
        this.cells = new Dictionary<string, object>();

        try
        {
            string json = File.ReadAllText(filename);
            var data = JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, Dictionary<string, string>>>>(json);
            if (data == null) {
                throw new SpreadsheetReadWriteException("Empty data in JSON.");
            }

            if (!data.ContainsKey("Cells"))
            {
                throw new SpreadsheetReadWriteException("Invalid file format.");
            }

            foreach (var cell in data["Cells"])
            {
                string name = cell.Key;
                string content = cell.Value["StringForm"];

                SetContentsOfCell(name, content);
            }

            Changed = false;
        }
        catch (Exception e)
        {
            throw new SpreadsheetReadWriteException("The file can not be loaded into a spreadsheet: " + e.Message);
        }
    }


    /// <summary>
    ///   <para>
    ///     Writes the contents of this spreadsheet to the named file using a JSON format.
    ///     If the file already exists, overwrite it.
    ///   </para>
    ///   <para>
    ///     The output JSON should look like the following.
    ///   </para>
    ///   <para>
    ///     For example, consider a spreadsheet that contains a cell "A1" 
    ///     with contents being the double 5.0, and a cell "B3" with contents 
    ///     being the Formula("A1+2"), and a cell "C4" with the contents "hello".
    ///   </para>
    ///   <para>
    ///      This method would produce the following JSON string:
    ///   </para>
    ///   <code>
    ///   {
    ///     "Cells": {
    ///       "A1": {
    ///         "StringForm": "5"
    ///       },
    ///       "B3": {
    ///         "StringForm": "=A1+2"
    ///       },
    ///       "C4": {
    ///         "StringForm": "hello"
    ///       }
    ///     }
    ///   }
    ///   </code>
    ///   <para>
    ///     You can achieve this by making sure your data structure is a dictionary 
    ///     and that the contained objects (Cells) have property named "StringForm"
    ///     (if this name does not match your existing code, use the JsonPropertyName 
    ///     attribute).
    ///   </para>
    ///   <para>
    ///     There can be 0 cells in the dictionary, resulting in { "Cells" : {} } 
    ///   </para>
    ///   <para>
    ///     Further, when writing the value of each cell...
    ///   </para>
    ///   <list type="bullet">
    ///     <item>
    ///       If the contents is a string, the value of StringForm is that string
    ///     </item>
    ///     <item>
    ///       If the contents is a double d, the value of StringForm is d.ToString()
    ///     </item>
    ///     <item>
    ///       If the contents is a Formula f, the value of StringForm is "=" + f.ToString()
    ///     </item>
    ///   </list>
    /// </summary>
    /// <param name="filename"> The name (with path) of the file to save to.</param>
    /// <exception cref="SpreadsheetReadWriteException">
    ///   If there are any problems opening, writing, or closing the file, 
    ///   the method should throw a SpreadsheetReadWriteException with an
    ///   explanatory message.
    /// </exception>
    public void Save(string filename)
    {
        try
        {
            var cellsDictionary = new Dictionary<string, Dictionary<string, string>>();

            foreach (var cell in cells)
            {
                string stringForm;
                if (cell.Value is double d)
                {
                    stringForm = d.ToString();
                }
                else if (cell.Value is string s)
                {
                    stringForm = s;
                }
                else if (cell.Value is Formula f)
                {
                    stringForm = "=" + f.ToString();
                }
                else
                {
                    throw new SpreadsheetReadWriteException("Invalid cell content");
                }

                cellsDictionary[cell.Key] = new Dictionary<string, string>()
                {
                    { "StringForm", stringForm }
                };
            }

            var output = new Dictionary<string, object>
            {
                { "Cells", cellsDictionary }
            };

            string json = JsonSerializer.Serialize(output, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filename, json);
            Changed = false;
        }
        catch (Exception e)
        {
            throw new SpreadsheetReadWriteException("Error saving spreadsheet: " + e.Message);
        }
    }

    /// <summary>
    /// Generates a JSON representation of the spreadsheet, including all non-empty cells.
    /// </summary>
    /// <returns>
    /// A JSON string representing the spreadsheet, where each cell is stored with its name
    /// and content (either a string, double, or formula).
    /// </returns>
    /// <exception cref="SpreadsheetReadWriteException">
    /// Thrown if a cell contains an invalid content type.
    /// </exception>
    public string GetJsonRepresentation()
    {
        var cellsDictionary = new Dictionary<string, Dictionary<string, string>>();

        foreach (var cell in cells)
        {
            string stringForm;
            if (cell.Value is double d)
            {
                stringForm = d.ToString();
            }
            else if (cell.Value is string s)
            {
                stringForm = s;
            }
            else if (cell.Value is Formula f)
            {
                stringForm = "=" + f.ToString();
            }
            else
            {
                throw new SpreadsheetReadWriteException("Invalid cell content");
            }

            cellsDictionary[cell.Key] = new Dictionary<string, string>
        {
            { "StringForm", stringForm }
        };
        }

        var output = new Dictionary<string, object>
    {
        { "Cells", cellsDictionary }
    };

        return JsonSerializer.Serialize(output, new JsonSerializerOptions { WriteIndented = true });
    }

    /// <summary>
    /// Loads the spreadsheet from a JSON string and updates the current spreadsheet state.
    /// </summary>
    /// <param name="json">The JSON string representing a saved spreadsheet.</param>
    /// <exception cref="SpreadsheetReadWriteException">
    /// Thrown if the JSON format is invalid or cannot be parsed.
    /// </exception>
    public void LoadFromJson(string json)
    {
        try
        {
            var data = JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, Dictionary<string, string>>>>(json);

            if (data == null)
            {
                throw new SpreadsheetReadWriteException("Empty data in JSON.");
            }

            if (!data.ContainsKey("Cells"))
            {
                throw new SpreadsheetReadWriteException("Invalid file format.");
            }

            // clear the old datas to store the new datas
            this.cells.Clear();
            this.dependencyGraph = new DependencyGraph();

            foreach (var cell in data["Cells"])
            {
                string name = cell.Key;
                string content = cell.Value["StringForm"];

                SetContentsOfCell(name, content);
            }

            Changed = false;
        }
        catch (Exception e)
        {
            throw new SpreadsheetReadWriteException("Error loading spreadsheet: " + e.Message);
        }
    }



    /// <summary>
    ///   <para>
    ///     Return the value of the named cell.
    ///   </para>
    /// </summary>
    /// <param name="name"> The cell in question. </param>
    /// <returns>
    ///   Returns the value (as opposed to the contents) of the named cell.  The return
    ///   value should be either a string, a double, or a CS3500.Formula.FormulaError.
    ///   If current content not exist, will be treat as 0.
    /// </returns>
    /// <exception cref="InvalidNameException">
    ///   If the provided name is invalid, throws an InvalidNameException.
    /// </exception>
    public object GetCellValue(string name)
    {
        IsValidName(name);

        if (this.cells == null) { return 0.00; }
        object content = this.cells.ContainsKey(name) ? this.cells[name] : 0.00;

        if (content is Formula)
        {
            return ((Formula)content).Evaluate(s => (double)GetCellValue(s));
        }

        return content;
    }

    /// <summary>
    ///   <para>
    ///     Set the contents of the named cell to be the provided string
    ///     which will either represent (1) a string, (2) a number, or 
    ///     (3) a formula (based on the prepended '=' character).
    ///   </para>
    ///   <para>
    ///     Rules of parsing the input string:
    ///   </para>
    ///   <list type="bullet">
    ///     <item>
    ///       <para>
    ///         If 'content' parses as a double, the contents of the named
    ///         cell becomes that double.
    ///       </para>
    ///     </item>
    ///     <item>
    ///         If the string does not begin with an '=', the contents of the 
    ///         named cell becomes 'content'.
    ///     </item>
    ///     <item>
    ///       <para>
    ///         If 'content' begins with the character '=', an attempt is made
    ///         to parse the remainder of content into a Formula f using the Formula
    ///         constructor.  There are then three possibilities:
    ///       </para>
    ///       <list type="number">
    ///         <item>
    ///           If the remainder of content cannot be parsed into a Formula, a 
    ///           CS3500.Formula.FormulaFormatException is thrown.
    ///         </item>
    ///         <item>
    ///           Otherwise, if changing the contents of the named cell to be f
    ///           would cause a circular dependency, a CircularException is thrown,
    ///           and no change is made to the spreadsheet.
    ///         </item>
    ///         <item>
    ///           Otherwise, the contents of the named cell becomes f.
    ///         </item>
    ///       </list>
    ///     </item>
    ///   </list>
    /// </summary>
    /// <returns>
    ///   <para>
    ///     The method returns a list consisting of the name plus the names 
    ///     of all other cells whose value depends, directly or indirectly, 
    ///     on the named cell. The order of the list should be any order 
    ///     such that if cells are re-evaluated in that order, their dependencies 
    ///     are satisfied by the time they are evaluated.
    ///   </para>
    ///   <example>
    ///     For example, if name is A1, B1 contains A1*2, and C1 contains B1+A1, the
    ///     list {A1, B1, C1} is returned.
    ///   </example>
    /// </returns>
    /// <exception cref="InvalidNameException">
    ///     If name is invalid, throws an InvalidNameException.
    /// </exception>
    /// <exception cref="CircularException">
    ///     If a formula would result in a circular dependency, throws CircularException.
    /// </exception>
    public IList<string> SetContentsOfCell(string name, string content)
    {
        IsValidName(name);

        if (double.TryParse(content, out double number))
        {
            return SetCellContents(name, number);
        }
        else if (content.StartsWith("="))
        {
            try
            {
                Formula formula = new Formula(content.Substring(1));
                return SetCellContents(name, formula);
            }
            catch (FormulaFormatException e)
            {
                throw new SpreadsheetReadWriteException("Invalid formula: " + e.Message);
            }
        }
        else
        {
            return SetCellContents(name, content);
        }


    }

    /// <summary>
    ///   Returns an enumeration, without duplicates, of the names of all cells whose
    ///   values depend directly on the value of the named cell.
    /// </summary>
    /// <param name="name"> This <b>MUST</b> be a valid name.  </param>
    /// <returns>
    ///   <para>
    ///     Returns an enumeration, without duplicates, of the names of all cells
    ///     that contain formulas containing name.
    ///   </para>
    ///   <para>For example, suppose that: </para>
    ///   <list type="bullet">
    ///      <item>A1 contains 3</item>
    ///      <item>B1 contains the formula A1 * A1</item>
    ///      <item>C1 contains the formula B1 + A1</item>
    ///      <item>D1 contains the formula B1 - C1</item>
    ///   </list>
    ///   <para> The direct dependents of A1 are B1 and C1. </para>
    /// </returns>
    private IEnumerable<string> GetDirectDependents(string name)
    {
        return dependencyGraph.GetDependents(name);
    }

    /// <summary>
    ///   <para>
    ///     This method is implemented for you, but makes use of your GetDirectDependents.
    ///   </para>
    ///   <para>
    ///     Returns an enumeration of the names of all cells whose values must
    ///     be recalculated, assuming that the contents of the cell referred
    ///     to by name has changed.  The cell names are enumerated in an order
    ///     in which the calculations should be done.
    ///   </para>
    ///   <exception cref="CircularException">
    ///     If the cell referred to by name is involved in a circular dependency,
    ///     throws a CircularException.
    ///   </exception>
    ///   <para>
    ///     For example, suppose that:
    ///   </para>
    ///   <list type="number">
    ///     <item>
    ///       A1 contains 5
    ///     </item>
    ///     <item>
    ///       B1 contains the formula A1 + 2.
    ///     </item>
    ///     <item>
    ///       C1 contains the formula A1 + B1.
    ///     </item>
    ///     <item>
    ///       D1 contains the formula A1 * 7.
    ///     </item>
    ///     <item>
    ///       E1 contains 15
    ///     </item>
    ///   </list>
    ///   <para>
    ///     If A1 has changed, then A1, B1, C1, and D1 must be recalculated,
    ///     and they must be recalculated in an order which has A1 first, and B1 before C1
    ///     (there are multiple such valid orders).
    ///     The method will produce one of those enumerations.
    ///   </para>
    ///   <para>
    ///      PLEASE NOTE THAT THIS METHOD DEPENDS ON THE METHOD GetDirectDependents.
    ///      IT WON'T WORK UNTIL GetDirectDependents IS IMPLEMENTED CORRECTLY.
    ///   </para>
    /// </summary>
    /// <param name="name"> The name of the cell.  Requires that name be a valid cell name.</param>
    /// <returns>
    ///    Returns an enumeration of the names of all cells whose values must
    ///    be recalculated.
    /// </returns>
    private IEnumerable<string> GetCellsToRecalculate(string name)
    {
        LinkedList<string> changed = new();
        HashSet<string> visited = [];
        Visit(name, name, visited, changed);
        return changed;
    }

    /// <summary>
    ///   A helper method for the GetCellsToRecalculate method.
    ///   This method performs a depth-first search (DFS) to traverse the dependency graph of cells,
    ///   ensuring that no circular dependencies exist and building a list of cells to recalculate
    ///   in the correct order.
    /// </summary>
    /// <param name="start">
    ///   The name of the starting cell from which the traversal began.
    ///   This is used to detect circular dependencies.
    /// </param>
    /// <param name="name">
    ///   The name of the current cell being visited in the traversal.
    /// </param>
    /// <param name="visited">
    ///   A set of cell names that have already been visited during the traversal.
    ///   This prevents revisiting cells and infinite loops.
    /// </param>
    /// <param name="changed">
    ///   A linked list that stores the names of cells to be recalculated.
    ///   Cells are added in reverse order (from dependencies to dependents) to ensure correct recalculation order.
    /// </param>
    /// <exception cref="CircularException">
    ///   Thrown if a circular dependency is detected during the traversal.
    /// </exception>
    private void Visit(string start, string name, ISet<string> visited, LinkedList<string> changed)
    {
        visited.Add(name);
        var temp = GetDirectDependents(name);
      
        foreach (string n in GetDirectDependents(name))
        {
            if (n.Equals(start))
            {
                throw new CircularException();
            }
            else if (!visited.Contains(n))
            {
                Visit(start, n, visited, changed);
            }
        }

        changed.AddFirst(name);
    }

    /// <summary>
    ///   <para>
    ///     This method removes dependencies for a given cell name.
    ///   </para>
    ///   <para>
    ///     If the specified cell contains a formula, it removes dependencies 
    ///     associated with that formula.
    ///   </para>
    ///   <para>
    ///     Specifically, for each variable referenced in the formula, 
    ///     the method removes its dependency on the given cell.
    ///   </para>
    ///   <para>
    ///     Additionally, it removes any self-referencing dependency for the cell.
    ///   </para>
    /// </summary>
    /// <param name="name"> The name of the cell whose dependencies should be removed. </param>
    private void removeHelper(string name)
    {
        var dependees = this.dependencyGraph.GetDependees(name).ToList();
        foreach (string d in dependees)
        {
            this.dependencyGraph.RemoveDependency(d, name);
        }
    }

    /// <summary>
    /// A helper method that either updates an existing cell's content
    /// or adds a new entry to the cells dictionary. In either case,
    /// the spreadsheet's Changed property is set to true, indicating
    /// that modifications have been made since the last save.
    /// </summary>
    /// <param name="name">
    /// The normalized name of the cell to be updated or created.
    /// </param>
    /// <param name="obj">
    /// The new content for the cell (could be a double, string, or Formula).
    /// </param>
    private void addOrReplaceHelper(string name, object obj)
    {
        if (this.cells.ContainsKey(name))
        {
            this.cells[name] = obj;
            Changed = true;
        }
        else
        {
            this.cells.Add(name, obj);
            Changed = true;
        }
    }

}

/// <summary>
/// <para>
///   Thrown to indicate that a read or write attempt has failed with
///   an expected error message informing the user of what went wrong.
/// </para>
/// </summary>
public class SpreadsheetReadWriteException : Exception
{
    /// <summary>
    ///   <para>
    ///     Creates the exception with a message defining what went wrong.
    ///   </para>
    /// </summary>
    /// <param name="msg"> An informative message to the user. </param>
    public SpreadsheetReadWriteException( string msg )
    : base( msg )
    {
    }
}

