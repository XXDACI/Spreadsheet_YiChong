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

    private bool formulaMode = false;
    private bool darkModeOn = false;
    /// <summary>
    ///   <para> Gets or sets the data for all of the cells in the spreadsheet GUI. </para>
    ///   <remarks>Backing Store for HTML</remarks>
    /// </summary>
    private string?[,] CellsBackingStore { get; set; } = new string?[ROWS, COLS];

    private string? corrdinatex;
    private string? corrdinatey;
    private int rowSelected;
    private int colSelected;
    private Spreadsheet sheet = new Spreadsheet();
    private bool editingCell;
    private string?[,] value { get; set; } = new string?[ROWS, COLS];
    private string?[,] oldvalue { get; set; } = new string?[ROWS, COLS];

    private string errorMessage = ""; //set the error message for every kinda error

    /// <summary> 
    /// Handler for when a cell is clicked
    /// </summary>
    /// <param name="row">The row component of the cell's coordinates</param>
    /// <param name="col">The column component of the cell's coordinates</param>
    private void CellClicked( int row, int col )
    {

        corrdinatex = (row+1).ToString();
        corrdinatey = Alphabet[col].ToString();
        rowSelected = row;
        colSelected = col;
        editingCell = false;
        try {
            var item = sheet.GetCellValue(corrdinatey + corrdinatex);
            Console.WriteLine(sheet.GetCellValue(corrdinatey + corrdinatex));
        }catch (Exception ex) {
            Console.WriteLine(ex.Message); 
        }
        //HighLightColor(row, col);
      

    }

    //private void HighLightColor(int row, int col) { 

    //}

    private void CellDoubleClick(int row, int col) {
        corrdinatex = (row + 1).ToString();
        corrdinatey = Alphabet[col].ToString();
        rowSelected = row;
        colSelected = col;
        editingCell = true;
        try
        {
            var item = sheet.GetCellValue(corrdinatey + corrdinatex);
            Console.WriteLine(sheet.GetCellValue(corrdinatey + corrdinatex));
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    private async Task displayFormula() {
        formulaMode = !formulaMode;
        darkModeOn =  await JSRuntime.InvokeAsync<bool>("getDarkModeState");
        await JSRuntime.InvokeVoidAsync("changeDisplayModeText");
    }

    private async void UpdateCellContent()
    {
        
        string newContent = CellsBackingStore[rowSelected, colSelected];

        string cellName = corrdinatey + corrdinatex;


            ///********************************************************************************************
       
            
            IList<string> recalculated = sheet.SetContentsOfCell(cellName, newContent);

            foreach (string changedCellName in recalculated)
            {
                Match match = Regex.Match(changedCellName, @"([a-zA-Z]+)(\d+)");

                (int changedRow, int changedCol) = ((int.Parse(match.Groups[2].Value)) - 1, RowNameToNumber((match.Groups[1].Value).ToUpper()));

                object val = sheet.GetCellValue(changedCellName);
                if (val is double d)
                {
                    //CellsBackingStore[rowSelected, colSelected] = d.ToString();
                    value[changedRow, changedCol] = d.ToString();
                    oldvalue[changedRow, changedCol] = d.ToString();
                }
                else if (val is Formula f)
                {
                    //CellsBackingStore[rowSelected, colSelected] = f.ToString();
                    value[changedRow, changedCol] = f.ToString();
                    oldvalue[changedRow, changedCol] = newContent;
                }
                else if (val is FormulaError) {
                    await ShowErrorAlert("Error: " + val.ToString());
                    //value[changedRow, changedCol] = val?.ToString() ?? "";
                    CellsBackingStore[changedRow, changedCol] = oldvalue[changedRow, changedCol];

                }
                else
                {
                    //CellsBackingStore[rowSelected, colSelected] = val?.ToString() ?? "";
                    value[changedRow, changedCol] = val?.ToString() ?? "";
                    oldvalue[changedRow, changedCol] = newContent;
                }
            }
       
            ///*********************************************************************************************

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
        // Make sure it's uppercase for simplicity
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
                    StateHasChanged(); // redraw the GUI for this error message
                    return;
                }

                using var stream = file.OpenReadStream();
                using var reader = new StreamReader(stream);

                // fileContent will contain the contents of the loaded file
                fileContent = await reader.ReadToEndAsync();

                this.sheet.LoadFromJson( fileContent );
                // update webpage set @value and @BackStore

                HashSet<string> allkeys = (HashSet<string>)this.sheet.GetNamesOfAllNonemptyCells();
                foreach (string cellName in allkeys) {

                    int col = RowNameToNumber(cellName.Substring(0, 1));
                    int row = int.Parse(cellName.Substring(1,cellName.Length - 1)) - 1;
                    CellsBackingStore[row, col] = sheet.GetCellContents(cellName).ToString();
                    value[row, col] = sheet.GetCellValue(cellName).ToString();
                }


                this.errorMessage = ""; // clear the errormessage

                StateHasChanged();
            }
        }
        catch ( Exception e )
        {
            Debug.WriteLine( "an error occurred while loading the file..." + e );
        }
    }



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
