// <copyright file="SpreadsheetPage.razor.cs" company="UofU-CS3500">
// Copyright (c) 2024 UofU-CS3500. All rights reserved.
// </copyright>

namespace GUI.Client.Pages;

using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using System.Diagnostics;
using CS3500.Spreadsheet;
using System.Text.RegularExpressions;
using CS3500.Formula;

/// <summary>
/// TODO: Fill in
/// </summary>
public partial class SpreadsheetPage
{
    /// <summary>
    /// Based on your computer, you could shrink/grow this value based on performance.
    /// </summary>
    private const int ROWS = 50;

    /// <summary>
    /// Number of columns, which will be labeled A-Z.
    /// </summary>
    private const int COLS = 26;

    /// <summary>
    /// Provides an easy way to convert from an index to a letter (0 -> A)
    /// </summary>
    private char[] Alphabet { get; } = "ABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray();


    /// <summary>
    ///   Gets or sets the name of the file to be saved
    /// </summary>
    private string FileSaveName { get; set; } = "Spreadsheet.sprd";

    /// <summary>
    /// Indicates whether the spreadsheet cells are displayed in “formula mode” 
    /// rather than showing evaluated values. 
    /// <list type="bullet">
    ///   <item><description><c>true</c> means cells show their formulas.</description></item>
    ///   <item><description><c>false</c> means cells display their evaluated values.</description></item>
    /// </list>
    /// </summary>
    private bool formulaMode = false;

    /// <summary>
    /// Indicates whether the “dark mode” theme is currently enabled.
    /// <list type="bullet">
    ///   <item><description><c>true</c> means the UI is shown in dark mode.</description></item>
    ///   <item><description><c>false</c> means the UI is in light mode.</description></item>
    /// </list>
    /// </summary>
    private bool darkModeOn = false;

    /// <summary>
    ///   <para> Gets or sets the data for all of the cells in the spreadsheet GUI. </para>
    ///   <remarks>Backing Store for HTML</remarks>
    /// </summary>
    private string?[,] CellsBackingStore { get; set; } = new string?[ROWS, COLS];

    /// <summary>
    /// The row coordinate of the currently selected cell.
    /// </summary>
    private string? corrdinatex;

    /// <summary>
    /// The column coordinate of the currently selected cell.
    /// </summary>
    private string? corrdinatey;

    /// <summary>
    /// The row index of the currently selected cell.
    /// </summary>
    private int rowSelected;

    /// <summary>
    /// The column index of the currently selected cell.
    /// </summary>
    private int colSelected;

    /// <summary>
    /// initializing spreadsheet.
    /// </summary>
    private Spreadsheet sheet = new Spreadsheet();

    /// <summary>
    /// Indicates if the user is currently editing a cell.
    /// </summary>
    private bool editingCell;

    /// <summary>
    /// 2D array that stores the computed or displayed value for each cell.
    /// </summary>
    private string[,] value { get; set; } = new string[ROWS, COLS];

    /// <summary>
    /// 2D array that stores the old value for each cell, used to revert
    /// if a formula error occurs.
    /// </summary>
    private string[,] oldvalue { get; set; } = new string[ROWS, COLS];

    /// <summary>
    /// Holds any error message to be displayed in the UI.
    /// </summary>
    private string errorMessage = "";

    /// <summary>
    /// On component initialization, default to (row=0, col=0) => A1
    /// </summary>
    protected override void OnInitialized()
    {
        rowSelected = 0;
        colSelected = 0;
        corrdinatey = Alphabet[colSelected].ToString(); 
        corrdinatex = (rowSelected + 1).ToString();    

        base.OnInitialized();
    }

    /// <summary> 
    /// Handler for when a cell is clicked
    /// </summary>
    /// <param name="row">The row component of the cell's coordinates</param>
    /// <param name="col">The column component of the cell's coordinates</param>
    private void CellClicked( int row, int col )
    {
        rowSelected = row;
        colSelected = col;

        corrdinatex = (row + 1).ToString();    
        corrdinatey = Alphabet[col].ToString();  
        editingCell = false;
    }

    /// <summary>
    /// Clears the entire spreadsheet by resetting the underlying model and
    /// re-initializing local 2D arrays used to store cell contents and values.
    /// </summary>
    private void clearSpreadSheet()
    {
        sheet = new Spreadsheet();
        CellsBackingStore = new string[ROWS, COLS];
        value = new string[ROWS, COLS];
        oldvalue = new string[ROWS, COLS];
    }

    /// <summary>
    /// Toggles the display mode between showing formulas and showing evaluated cell values.
    /// Also synchronizes the local <c>darkModeOn</c> field with the JS runtime, and updates the
    /// display-mode button text.
    /// </summary>
    /// <returns>An awaitable task.</returns>
    private async Task displayFormula() 
    {
        formulaMode = !formulaMode;
        darkModeOn =  await JSRuntime.InvokeAsync<bool>("getDarkModeState");
        await JSRuntime.InvokeVoidAsync("changeDisplayModeText");
    }

    /// <summary>
    /// Triggered after the user finishes editing a cell. Updates the underlying Spreadsheet model,
    /// recalculates any dependent cells, handles formula errors, and updates the UI state.
    /// </summary>
    private async void UpdateCellContent()
    {
        if (rowSelected.ToString() == null && colSelected.ToString() == null && corrdinatex == null && corrdinatey == null)
        {
            rowSelected = 0; 
            colSelected = 0;
            corrdinatey = "A"; 
            corrdinatex = "1";
        }
        string newContent = CellsBackingStore[rowSelected, colSelected];

        string cellName = corrdinatey + corrdinatex;

        IList<string> recalculated = sheet.SetContentsOfCell(cellName, newContent);

        foreach (string changedCellName in recalculated)
        {
            Match match = Regex.Match(changedCellName, @"([a-zA-Z]+)(\d+)");

            (int changedRow, int changedCol) = ((int.Parse(match.Groups[2].Value)) - 1, RowNameToNumber((match.Groups[1].Value).ToUpper()));

            object val = sheet.GetCellValue(changedCellName);

            if (val is double d)
            {
                value[changedRow, changedCol] = d.ToString();
                oldvalue[changedRow, changedCol] = d.ToString();
            }
            else if (val is Formula f)
            {
                value[changedRow, changedCol] = f.ToString();
                oldvalue[changedRow, changedCol] = newContent;
            }
            else if (val is FormulaError) {
                await ShowErrorAlert("Error: " + val.ToString());
                CellsBackingStore[changedRow, changedCol] = oldvalue[changedRow, changedCol];
            }
            else
            {
                value[changedRow, changedCol] = val?.ToString() ?? "";
                oldvalue[changedRow, changedCol] = newContent;
            }
        }

        StateHasChanged();
       
    }

    /// <summary>
    /// Simple helper to show an error popup via JS alert().
    /// </summary>
    private async Task ShowErrorAlert(string errorMsg)
    {
        await JSRuntime.InvokeVoidAsync("alert", errorMsg);
    }

    /// <summary>
    /// Converts an Excel-style column name (A, B, ..., Z, AA, AB, ...) into a 1-based column index.
    /// A -> 1, B -> 2, ..., Z -> 26, AA -> 27, AB -> 28, etc.
    /// </summary>
    public static int RowNameToNumber(string colName)
    {
        colName = colName.ToUpperInvariant();

        int result = 0;
        foreach (char c in colName)
        {
            
            result *= 26;

            result += (c - 'A');
        }
        return result;
    }


    /// <summary>
    /// Saves the current spreadsheet, by providing a download of a file
    /// containing the json representation of the spreadsheet.
    /// </summary>
    private async void SaveFile()
    {
        await JSRuntime.InvokeVoidAsync("downloadFile", FileSaveName,
            this.sheet.GetJsonRepresentation());
    }

    /// <summary>
    /// This method will run when the file chooser is used, for loading a file.
    /// Uploads a file containing a json representation of a spreadsheet, and 
    /// replaces the current sheet with the loaded one.
    /// </summary>
    /// <param name="args">The event arguments, which contains the selected file name</param>
    private async void HandleFileChooser( EventArgs args )
    {
        try
        {
            string fileContent = string.Empty;

            InputFileChangeEventArgs eventArgs = args as InputFileChangeEventArgs ?? throw new Exception("unable to get file name");
            if ( eventArgs.FileCount == 1 )
            {
                var file = eventArgs.File;
                if ( file is null ) { return; }

                if (!file.Name.EndsWith(".sprd", StringComparison.OrdinalIgnoreCase))
                {
                    this.errorMessage = "Invalid file format, please upload a \".sprd\" file.";
                    StateHasChanged(); 
                    return;
                }

                using var stream = file.OpenReadStream();
                using var reader = new StreamReader(stream);

                fileContent = await reader.ReadToEndAsync();

                this.sheet.LoadFromJson( fileContent );

                HashSet<string> allkeys = (HashSet<string>)this.sheet.GetNamesOfAllNonemptyCells();

                foreach (string cellName in allkeys) {

                    int col = RowNameToNumber(cellName.Substring(0, 1));
                    int row = int.Parse(cellName.Substring(1,cellName.Length - 1)) - 1;
                    CellsBackingStore[row, col] = sheet.GetCellContents(cellName).ToString();
                    value[row, col] = sheet.GetCellValue(cellName).ToString();
                }


                this.errorMessage = "";

                StateHasChanged();
            }
        }
        catch ( Exception e )
        {
            Debug.WriteLine( "an error occurred while loading the file..." + e );
            this.errorMessage = $"file info error: {e.Message}";
            StateHasChanged();
        }
    }

    /// <summary>
    /// Toggles the UI between dark mode and light mode by invoking a JavaScript function.
    /// </summary>
    private async Task changeToDarkMod()
    {
        darkModeOn = await JSRuntime.InvokeAsync<bool>("clickChangeToDarkMod");
    }

    /// <summary>
    /// Shut down the error window
    /// </summary>
    private void CloseErrorMessage()
    {
        this.errorMessage = ""; //clear the error message
        StateHasChanged(); //redraw
    }
}
