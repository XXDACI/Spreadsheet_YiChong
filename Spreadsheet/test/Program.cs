// See https://aka.ms/new-console-template for more information
using CS3500.Formula;
using CS3500.Spreadsheet;
using System.Runtime.Intrinsics.X86;

Spreadsheet ss = new Spreadsheet();
ss.SetContentsOfCell("A1", "= 1 + 1");
ss.SetContentsOfCell("B2", "1");
ss.SetContentsOfCell("C3", "Hello");

var val = ss.GetNamesOfAllNonemptyCells();
Console.WriteLine(val.ToString); 
