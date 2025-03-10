using CS3500.Formula;
using CS3500.Spreadsheet;
using Microsoft.VisualBasic;
using Newtonsoft.Json.Linq;
using System;
using System.Reflection;
//using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SpreadsheetTests
{
    [TestClass]
    public sealed class Test1
    {
        //    ///  < summary >
        //    ///    SeeTitle
        //    ///  </ summary >
        //    ///  < exception cref="InvalidNameException">
        //    ///    Expected exception when getting cell contents with an invalid cell name "1AA".
        //    ///  </exception>
        //    [TestMethod]
        //    [ExpectedException(typeof(InvalidNameException))]
        //    public void EmptySpreadsheetGetCellContentsTest1()
        //    {
        //        Spreadsheet sheet = new Spreadsheet();
        //        sheet.GetCellContents("1AA");
        //    }

        //    /// <summary>
        //    ///  SeeTitle
        //    /// </summary>
        //    /// <remarks>
        //    ///  Tests getting cell contents with a valid cell name "AA1".
        //    /// </remarks>
        //    [TestMethod()]
        //    public void EmptySpreadsheetGetCellContentsTest2()
        //    {
        //        Spreadsheet sheet = new Spreadsheet();
        //        sheet.GetCellContents("AA1");
        //    }

        //    /// <summary>
        //    ///   Test basic functions of setting cells with formulas and verifying their contents.
        //    /// </summary>
        //    /// <remarks>
        //    ///   Tests setting cell contents with formulas and ensures the correct values are stored and retrieved.
        //    /// </remarks>
        //    [TestMethod()]
        //    public void SimpleSetCellTest1()
        //    {
        //        Spreadsheet sheet = new Spreadsheet();
        //        ISet<string> result;
        //        sheet.SetCellContents("B1", new Formula("A1*2"));
        //        sheet.SetCellContents("C1", new Formula("B1+A1"));
        //        sheet.SetCellContents("A1", new Formula("D3+1"));

        //        object a1Contents = sheet.GetCellContents("A1");
        //        object b1Contents = sheet.GetCellContents("B1");
        //        object c1Contents = sheet.GetCellContents("C1");
        //        result = sheet.GetNamesOfAllNonemptyCells();
        //        ISet<string> temp = new HashSet<string> { "A1", "B1", "C1" };

        //        CollectionAssert.AreEquivalent(temp.ToList(), result.ToList());
        //        Assert.AreEqual(new Formula("D3+1"), a1Contents);
        //        Assert.AreEqual(new Formula("A1*2"), b1Contents);
        //        Assert.AreEqual(new Formula("B1+A1"), c1Contents);
        //    }

        //    /// <summary>
        //    ///   Test basic functions of setting cells with numbers and strings.
        //    /// </summary>
        //    /// <remarks>
        //    ///   Tests setting cell contents with numbers and strings and verifies the stored values.
        //    /// </remarks>
        //    [TestMethod()]
        //    public void SimpleSetCellTest2()
        //    {
        //        Spreadsheet sheet = new Spreadsheet();
        //        ISet<string> result;
        //        sheet.SetCellContents("B1", 3);
        //        sheet.SetCellContents("C1", "Hello World");

        //        object b1Contents = sheet.GetCellContents("B1");
        //        object c1Contents = sheet.GetCellContents("C1");
        //        result = sheet.GetNamesOfAllNonemptyCells();
        //        ISet<string> temp = new HashSet<string> { "B1", "C1" };

        //        CollectionAssert.AreEquivalent(temp.ToList(), result.ToList());
        //        Assert.AreEqual(3.0, b1Contents);
        //        Assert.AreEqual("Hello World", c1Contents);
        //    }

        ///// <summary>
        /////   Test replacing cell contents with numbers, strings, and formulas.
        ///// </summary>
        ///// <remarks>
        /////   Tests replacing existing cell contents with new values and ensures the updates are correct.
        ///// </remarks>
        //[TestMethod()]
        //public void SimpleSetCellNumberRepalcingTest()
        //{
        //    Spreadsheet sheet = new Spreadsheet();
        //    sheet.SetCellContents("A1", 1);
        //    sheet.SetCellContents("B1", 3.45);
        //    sheet.SetCellContents("C1", 1.34E4);

        //    sheet.SetCellContents("A1", 5 + 2);
        //    sheet.SetCellContents("B1", "Hello World");
        //    sheet.SetCellContents("C1", new Formula("Ass1 + 123"));

        //    object a1Contents = sheet.GetCellContents("A1");
        //    object b1Contents = sheet.GetCellContents("B1");
        //    object c1Contents = sheet.GetCellContents("C1");

        //    Assert.AreEqual(7.0, a1Contents);
        //    Assert.AreEqual("Hello World", b1Contents);
        //    Assert.AreEqual(new Formula("Ass1 + 123"), c1Contents);
        //}

        //    /// <summary>
        //    ///   Test replacing cell contents with numbers, empty strings, and formulas.
        //    /// </summary>
        //    /// <remarks>
        //    ///   Tests replacing cell contents and ensures empty strings and formulas are handled correctly.
        //    /// </remarks>
        //    [TestMethod()]
        //    public void SimpleSetCellRepalcingTest2()
        //    {
        //        Spreadsheet sheet = new Spreadsheet();
        //        sheet.SetCellContents("A1", "Hello World");
        //        sheet.SetCellContents("B1", "Hello World");
        //        sheet.SetCellContents("C1", "Hello World");
        //        sheet.SetCellContents("D1", "Hello World");

        //        sheet.SetCellContents("A1", 5 + 2);
        //        sheet.SetCellContents("B1", "");
        //        sheet.SetCellContents("C1", "Ni Hao");
        //        sheet.SetCellContents("D1", new Formula("a1 + 1"));

        //        object a1Contents = sheet.GetCellContents("A1");
        //        object b1Contents = sheet.GetCellContents("B1");
        //        object c1Contents = sheet.GetCellContents("C1");
        //        object d1Contents = sheet.GetCellContents("D1");

        //        Assert.AreEqual(7.0, a1Contents);
        //        Assert.AreEqual("", b1Contents);
        //        Assert.AreEqual("Ni Hao", c1Contents);
        //        Assert.AreEqual(new Formula("A1 + 1"), d1Contents);
        //    }

        //    /// <summary>
        //    ///   Test replacing cell contents with numbers, strings, and complex formulas.
        //    /// </summary>
        //    /// <remarks>
        //    ///   Tests replacing cell contents and ensures complex formulas are handled correctly.
        //    /// </remarks>
        //    [TestMethod()]
        //    public void SimpleSetCellRepalcingTest3()
        //    {
        //        Spreadsheet sheet = new Spreadsheet();
        //        sheet.SetCellContents("A1", new Formula("a2 + 1"));
        //        sheet.SetCellContents("B1", new Formula("a1 + 2"));
        //        sheet.SetCellContents("C1", new Formula("a1 + 3"));
        //        sheet.SetCellContents("D1", new Formula("a1 + 4"));

        //        sheet.SetCellContents("A1", 5 + 2);
        //        sheet.SetCellContents("B1", "");
        //        sheet.SetCellContents("C1", "Ni Hao");
        //        sheet.SetCellContents("D1", new Formula("b2 - 5 + C3"));

        //        object a1Contents = sheet.GetCellContents("A1");
        //        object b1Contents = sheet.GetCellContents("B1");
        //        object c1Contents = sheet.GetCellContents("C1");
        //        object d1Contents = sheet.GetCellContents("D1");

        //        Assert.AreEqual(7.0, a1Contents);
        //        Assert.AreEqual("", b1Contents);
        //        Assert.AreEqual("Ni Hao", c1Contents);
        //        Assert.AreEqual(new Formula("b2 - 5 + C3"), d1Contents);
        //    }

        //    ///  <summary>
        //    ///   Test for circular dependency exception when a cell references itself.
        //    /// </summary>
        //    /// <exception cref = "CircularException" >
        //    ///   Expected exception when a cell formula creates a circular dependency.
        //    /// </exception>
        //    [TestMethod()]
        //    [ExpectedException(typeof(CircularException))]
        //    public void CircularTest1()
        //    {
        //        Spreadsheet sheet = new Spreadsheet();
        //        sheet.SetCellContents("A1", new Formula("a1 + 1"));
        //    }

        //    /// < summary >
        //    ///   Test for circular dependency exception in a chain of cell references.
        //    /// </summary>
        //    /// <exception cref = "CircularException" >
        //    ///   Expected exception when a chain of cell formulas creates a circular dependency.
        //    /// </exception>
        //    [TestMethod()]
        //    [ExpectedException(typeof(CircularException))]
        //    public void CircularTest2()
        //    {
        //        Spreadsheet sheet = new Spreadsheet();
        //        sheet.SetCellContents("A1", new Formula("b2 + 1"));
        //        sheet.SetCellContents("B2", new Formula("c3 + 1"));
        //        sheet.SetCellContents("C3", new Formula("d4 + 1"));
        //        sheet.SetCellContents("D4", new Formula("e5 + 1"));
        //        sheet.SetCellContents("E5", new Formula("a1 + 1"));
        //    }

        //    // EMPTY SPREADSHEETS
        //    [TestMethod(), Timeout(2000)]
        //    [TestCategory("2")]
        //    [ExpectedException(typeof(InvalidNameException))]
        //    public void GetCellContents_InvalidName_Throws()
        //    {
        //        Spreadsheet s = new Spreadsheet();
        //        s.GetCellContents("1AA");
        //    }

        //    [TestMethod(), Timeout(2000)]
        //    [TestCategory("3")]
        //    public void GetCellContents_EmptyCell_Works()
        //    {
        //        Spreadsheet s = new Spreadsheet();
        //        Assert.AreEqual("", s.GetCellContents("A2"));
        //    }

        //    // SETTING CELL TO A DOUBLE
        //    [TestMethod(), Timeout(2000)]
        //    [TestCategory("5")]
        //    [ExpectedException(typeof(InvalidNameException))]
        //    public void SetCellContents_InvalidNameDouble_Throws()
        //    {
        //        Spreadsheet s = new Spreadsheet();
        //        s.SetCellContents("1A1A", 1.5);
        //    }

        //    [TestMethod(), Timeout(2000)]
        //    [TestCategory("6")]
        //    public void SetAndGet_Double_Works()
        //    {
        //        Spreadsheet s = new Spreadsheet();
        //        s.SetCellContents("Z7", 1.5);
        //        Assert.AreEqual(1.5, (double)s.GetCellContents("Z7"), 1e-9);
        //    }

        //    // SETTING CELL TO A STRING
        //    [TestMethod(), Timeout(2000)]
        //    [TestCategory("9")]
        //    [ExpectedException(typeof(InvalidNameException))]
        //    public void SetCellContents_InvalidNameString_Throws()
        //    {
        //        Spreadsheet s = new Spreadsheet();
        //        s.SetCellContents("1AZ", "hello");
        //    }

        //    [TestMethod(), Timeout(2000)]
        //    [TestCategory("10")]
        //    public void SetAndGet_String_Works()
        //    {
        //        Spreadsheet s = new Spreadsheet();
        //        s.SetCellContents("Z7", "hello");
        //        Assert.AreEqual("hello", s.GetCellContents("Z7"));
        //    }

        //    // SETTING CELL TO A FORMULA
        //    [TestMethod(), Timeout(2000)]
        //    [TestCategory("13")]
        //    [ExpectedException(typeof(InvalidNameException))]
        //    public void SetCellContents_InvalidNameFormula_Throws()
        //    {
        //        Spreadsheet s = new Spreadsheet();
        //        s.SetCellContents("1AZ", new Formula("2"));
        //    }

        //    [TestMethod(), Timeout(2000)]
        //    [TestCategory("14")]
        //    public void SetAndGet_Formula_Works()
        //    {
        //        Spreadsheet s = new Spreadsheet();
        //        s.SetCellContents("Z7", new Formula("3"));
        //        Formula f = (Formula)s.GetCellContents("Z7");
        //        Assert.AreEqual(new Formula("3"), f);
        //        Assert.AreNotEqual(new Formula("2"), f);
        //    }

        //    // CIRCULAR FORMULA DETECTION
        //    [TestMethod(), Timeout(2000)]
        //    [TestCategory("15")]
        //    [ExpectedException(typeof(CircularException))]
        //    public void SetCellContents_Circular_Throws()
        //    {
        //        Spreadsheet s = new Spreadsheet();
        //        s.SetCellContents("A1", new Formula("A2"));
        //        s.SetCellContents("A2", new Formula("A1"));
        //    }

        //    [TestMethod(), Timeout(2000)]
        //    [TestCategory("16")]
        //    [ExpectedException(typeof(CircularException))]
        //    public void SetCellContents_IndirectCircular_Throws()
        //    {
        //        Spreadsheet s = new Spreadsheet();
        //        s.SetCellContents("A1", new Formula("A2+A3"));
        //        s.SetCellContents("A3", new Formula("A4+A5"));
        //        s.SetCellContents("A5", new Formula("A6+A7"));
        //        s.SetCellContents("A7", new Formula("A1+A1"));
        //    }

        //    [TestMethod(), Timeout(2000)]
        //    [TestCategory("17")]
        //    [ExpectedException(typeof(CircularException))]
        //    public void SetCellContents_Circular_UndoesCellChanges()
        //    {
        //        Spreadsheet s = new Spreadsheet();
        //        try
        //        {
        //            s.SetCellContents("A1", new Formula("A2+A3"));
        //            s.SetCellContents("A2", 15);
        //            s.SetCellContents("A3", 30);
        //            s.SetCellContents("A2", new Formula("A3*A1"));
        //        }
        //        catch (CircularException)
        //        {
        //            var temp = s.GetCellValue("A2");
        //            Assert.AreEqual(15, (double)s.GetCellContents("A2"), 1e-9);
        //            throw; // C# shortcut to rethrow the same exception that was caught
        //        }
        //    }

        //    [TestMethod(), Timeout(2000)]
        //    [TestCategory("17b")]
        //    [ExpectedException(typeof(CircularException))]
        //    public void SetCellContents_Circular_UndoesGraphChanges()
        //    {
        //        Spreadsheet s = new Spreadsheet();
        //        try
        //        {
        //            s.SetCellContents("A1", new Formula("A2"));
        //            s.SetCellContents("A2", new Formula("A1"));
        //        }
        //        catch (CircularException)
        //        {
        //            Assert.AreEqual("", s.GetCellContents("A2"));
        //            Assert.IsTrue(new HashSet<string> { "A1" }.SetEquals(s.GetNamesOfAllNonemptyCells()));
        //            throw; // C# shortcut to rethrow the same exception that was caught
        //        }
        //    }

        //    // NONEMPTY CELLS
        //    [TestMethod(), Timeout(2000)]
        //    [TestCategory("18")]
        //    public void GetNames_Empty_Works()
        //    {
        //        Spreadsheet s = new Spreadsheet();
        //        Assert.IsFalse(s.GetNamesOfAllNonemptyCells().GetEnumerator().MoveNext());
        //    }

        //    [TestMethod(), Timeout(2000)]
        //    [TestCategory("19")]
        //    public void GetNames_ExplicitlySetEmpty_Works()
        //    {
        //        Spreadsheet s = new Spreadsheet();
        //        s.SetCellContents("B1", "");
        //        Assert.IsFalse(s.GetNamesOfAllNonemptyCells().GetEnumerator().MoveNext());
        //    }

        //    [TestMethod(), Timeout(2000)]
        //    [TestCategory("20")]
        //    public void GetNames_NonemptyCellString_Works()
        //    {
        //        Spreadsheet s = new Spreadsheet();
        //        s.SetCellContents("B1", "hello");
        //        Assert.IsTrue(new HashSet<string>(s.GetNamesOfAllNonemptyCells()).SetEquals(new HashSet<string>() { "B1" }));
        //    }

        //    [TestMethod(), Timeout(2000)]
        //    [TestCategory("21")]
        //    public void GetNames_NonemptyCellDouble_Works()
        //    {
        //        Spreadsheet s = new Spreadsheet();
        //        s.SetCellContents("B1", 52.25);
        //        Assert.IsTrue(new HashSet<string>(s.GetNamesOfAllNonemptyCells()).SetEquals(new HashSet<string>() { "B1" }));
        //    }

        //    [TestMethod(), Timeout(2000)]
        //    [TestCategory("22")]
        //    public void GetNames_NonemptyCellFormula_Works()
        //    {
        //        Spreadsheet s = new Spreadsheet();
        //        s.SetCellContents("B1", new Formula("3.5"));
        //        Assert.IsTrue(new HashSet<string>(s.GetNamesOfAllNonemptyCells()).SetEquals(new HashSet<string>() { "B1" }));
        //    }

        //    [TestMethod(), Timeout(2000)]
        //    [TestCategory("23")]
        //    public void GetNames_NonemptyCells_Works()
        //    {
        //        Spreadsheet s = new Spreadsheet();
        //        s.SetCellContents("A1", 17.2);
        //        s.SetCellContents("C1", "hello");
        //        s.SetCellContents("B1", new Formula("3.5"));
        //        Assert.IsTrue(new HashSet<string>(s.GetNamesOfAllNonemptyCells()).SetEquals(new HashSet<string>() { "A1", "B1", "C1" }));
        //    }

        //    // RETURN VALUE OF SET CELL CONTENTS
        //    [TestMethod(), Timeout(2000)]
        //    [TestCategory("24")]
        //    public void SetCellContents_Double_NoFalseDependencies()
        //    {
        //        Spreadsheet s = new Spreadsheet();
        //        s.SetCellContents("B1", "hello");
        //        s.SetCellContents("C1", new Formula("5"));
        //        Assert.IsTrue(s.SetCellContents("A1", 17.2).SequenceEqual(new List<string>() { "A1" }));
        //    }

        //    [TestMethod(), Timeout(2000)]
        //    [TestCategory("25")]
        //    public void SetCellContents_String_NoFalseDependencies()
        //    {
        //        Spreadsheet s = new Spreadsheet();
        //        s.SetCellContents("A1", 17.2);
        //        s.SetCellContents("C1", new Formula("5"));
        //        Assert.IsTrue(s.SetCellContents("B1", "hello").SequenceEqual(new List<string>() { "B1" }));
        //    }

        //    [TestMethod(), Timeout(2000)]
        //    [TestCategory("26")]
        //    public void SetCellContents_Formula_NoFalseDependencies()
        //    {
        //        Spreadsheet s = new Spreadsheet();
        //        s.SetCellContents("A1", 17.2);
        //        s.SetCellContents("B1", "hello");
        //        Assert.IsTrue(s.SetCellContents("C1", new Formula("5")).SequenceEqual(new List<string>() { "C1" }));
        //    }

        //    [TestMethod(), Timeout(2000)]
        //    [TestCategory("27")]
        //    public void SetCellContents_ChainDependencies_Works()
        //    {
        //        Spreadsheet s = new Spreadsheet();
        //        s.SetCellContents("A1", new Formula("A2+A3"));
        //        s.SetCellContents("A2", 6);
        //        s.SetCellContents("A3", new Formula("A2+A4"));
        //        s.SetCellContents("A4", new Formula("A2+A5"));
        //        Assert.IsTrue(s.SetCellContents("A5", 82.5).SequenceEqual(new List<string>() { "A5", "A4", "A3", "A1" }));
        //    }

        //    // CHANGING CELLS
        //    [TestMethod(), Timeout(2000)]
        //    [TestCategory("28")]
        //    public void SetCellContents_FormulaToDouble_Works()
        //    {
        //        Spreadsheet s = new Spreadsheet();
        //        s.SetCellContents("A1", new Formula("A2+A3"));
        //        s.SetCellContents("A1", 2.5);
        //        Assert.AreEqual(2.5, (double)s.GetCellContents("A1"), 1e-9);
        //    }

        //    [TestMethod(), Timeout(2000)]
        //    [TestCategory("29")]
        //    public void SetCellContents_FormulaToString_Works()
        //    {
        //        Spreadsheet s = new Spreadsheet();
        //        s.SetCellContents("A1", new Formula("A2+A3"));
        //        s.SetCellContents("A1", "Hello");
        //        Assert.AreEqual("Hello", (string)s.GetCellContents("A1"));
        //    }

        //    [TestMethod(), Timeout(2000)]
        //    [TestCategory("30")]
        //    public void SetCellContents_StringToFormula_Works()
        //    {
        //        Spreadsheet s = new Spreadsheet();
        //        s.SetCellContents("A1", "Hello");
        //        s.SetCellContents("A1", new Formula("23"));
        //        Assert.AreEqual(new Formula("23"), (Formula)s.GetCellContents("A1"));
        //        Assert.AreNotEqual(new Formula("24"), (Formula)s.GetCellContents("A1"));
        //    }

        //    // STRESS TESTS
        //    [TestMethod(), Timeout(2000)]
        //    [TestCategory("31")]
        //    public void TestStress1()
        //    {
        //        Spreadsheet s = new Spreadsheet();
        //        s.SetCellContents("A1", new Formula("B1+B2"));
        //        s.SetCellContents("B1", new Formula("C1-C2"));
        //        s.SetCellContents("B2", new Formula("C3*C4"));
        //        s.SetCellContents("C1", new Formula("D1*D2"));
        //        s.SetCellContents("C2", new Formula("D3*D4"));
        //        s.SetCellContents("C3", new Formula("D5*D6"));
        //        s.SetCellContents("C4", new Formula("D7*D8"));
        //        s.SetCellContents("D1", new Formula("E1"));
        //        s.SetCellContents("D2", new Formula("E1"));
        //        s.SetCellContents("D3", new Formula("E1"));
        //        s.SetCellContents("D4", new Formula("E1"));
        //        s.SetCellContents("D5", new Formula("E1"));
        //        s.SetCellContents("D6", new Formula("E1"));
        //        s.SetCellContents("D7", new Formula("E1"));
        //        s.SetCellContents("D8", new Formula("E1"));
        //        IList<String> cells = s.SetCellContents("E1", 0);
        //        Assert.IsTrue(new HashSet<string>() { "A1", "B1", "B2", "C1", "C2", "C3", "C4", "D1", "D2", "D3", "D4", "D5", "D6", "D7", "D8", "E1" }.SetEquals(cells));
        //    }

        //    // Repeated for extra weight
        //    [TestMethod(), Timeout(2000)]
        //    [TestCategory("32")]
        //    public void TestStress1a()
        //    {
        //        TestStress1();
        //    }
        //    [TestMethod(), Timeout(2000)]
        //    [TestCategory("33")]
        //    public void TestStress1b()
        //    {
        //        TestStress1();
        //    }
        //    [TestMethod(), Timeout(2000)]
        //    [TestCategory("34")]
        //    public void TestStress1c()
        //    {
        //        TestStress1();
        //    }

        //    [TestMethod(), Timeout(2000)]
        //    [TestCategory("35")]
        //    public void TestStress2()
        //    {
        //        Spreadsheet s = new Spreadsheet();
        //        ISet<String> cells = new HashSet<string>();
        //        for (int i = 1; i < 200; i++)
        //        {
        //            cells.Add("A" + i);
        //            Assert.IsTrue(cells.SetEquals(s.SetCellContents("A" + i, new Formula("A" + (i + 1)))));
        //        }
        //    }
        //    [TestMethod(), Timeout(2000)]
        //    [TestCategory("36")]
        //    public void TestStress2a()
        //    {
        //        TestStress2();
        //    }
        //    [TestMethod(), Timeout(2000)]
        //    [TestCategory("37")]
        //    public void TestStress2b()
        //    {
        //        TestStress2();
        //    }
        //    [TestMethod(), Timeout(2000)]
        //    [TestCategory("38")]
        //    public void TestStress2c()
        //    {
        //        TestStress2();
        //    }

        //    [TestMethod(), Timeout(2000)]
        //    [TestCategory("39")]
        //    public void TestStress3()
        //    {
        //        Spreadsheet s = new Spreadsheet();
        //        for (int i = 1; i < 200; i++)
        //        {
        //            s.SetCellContents("A" + i, new Formula("A" + (i + 1)));
        //        }
        //        try
        //        {
        //            s.SetCellContents("A150", new Formula("A50"));
        //            Assert.Fail();
        //        }
        //        catch (CircularException)
        //        {
        //        }
        //    }

        //    [TestMethod(), Timeout(2000)]
        //    [TestCategory("40")]
        //    public void TestStress3a()
        //    {
        //        TestStress3();
        //    }
        //    [TestMethod(), Timeout(2000)]
        //    [TestCategory("41")]
        //    public void TestStress3b()
        //    {
        //        TestStress3();
        //    }
        //    [TestMethod(), Timeout(2000)]
        //    [TestCategory("42")]
        //    public void TestStress3c()
        //    {
        //        TestStress3();
        //    }

        //[TestMethod(), Timeout(2000)]
        //[TestCategory("43")]
        //public void TestStress4()
        //{
        //    Spreadsheet s = new Spreadsheet();
        //    for (int i = 0; i < 500; i++)
        //    {
        //        s.SetCellContents("A1" + i, new Formula("A1" + (i + 1)));
        //    }
        //    LinkedList<string> firstCells = new LinkedList<string>();
        //    LinkedList<string> lastCells = new LinkedList<string>();
        //    for (int i = 0; i < 250; i++)
        //    {
        //        firstCells.AddFirst("A1" + i);
        //        lastCells.AddFirst("A1" + (i + 250));
        //    }
        //    Assert.IsTrue(s.SetCellContents("A1249", 25.0).SequenceEqual(firstCells));
        //    Assert.IsTrue(s.SetCellContents("A1499", 0).SequenceEqual(lastCells));
        //}
        //[TestMethod(), Timeout(2000)]
        //[TestCategory("44")]
        //public void TestStress4a()
        //{
        //    TestStress4();
        //}
        //[TestMethod(), Timeout(2000)]
        //[TestCategory("45")]
        //public void TestStress4b()
        //{
        //    TestStress4();
        //}
        //[TestMethod(), Timeout(2000)]
        //[TestCategory("46")]
        //public void TestStress4c()
        //{
        //    TestStress4();
        //}

        //    [TestMethod(), Timeout(2000)]
        //    [TestCategory("47")]
        //    public void TestStress5()
        //    {
        //        RunRandomizedTest(47, 2519);
        //    }

        //    [TestMethod(), Timeout(2000)]
        //    [TestCategory("48")]
        //    public void TestStress6()
        //    {
        //        RunRandomizedTest(48, 2521);
        //    }

        //    [TestMethod(), Timeout(2000)]
        //    [TestCategory("49")]
        //    public void TestStress7()
        //    {
        //        RunRandomizedTest(49, 2526);
        //    }

        //    [TestMethod(), Timeout(2000)]
        //    [TestCategory("50")]
        //    public void TestStress8()
        //    {
        //        RunRandomizedTest(50, 2521);
        //    }

        //    /// <summary>
        //    /// Sets random contents for a random cell 10000 times
        //    /// </summary>
        //    /// <param name="seed">Random seed</param>
        //    /// <param name="size">The known resulting spreadsheet size, given the seed</param>
        //    public void RunRandomizedTest(int seed, int size)
        //    {
        //        Spreadsheet s = new Spreadsheet();
        //        Random rand = new Random(seed);
        //        for (int i = 0; i < 10000; i++)
        //        {
        //            try
        //            {
        //                switch (rand.Next(3))
        //                {
        //                    case 0:
        //                        s.SetCellContents(randomName(rand), 3.14);
        //                        break;
        //                    case 1:
        //                        s.SetCellContents(randomName(rand), "hello");
        //                        break;
        //                    case 2:
        //                        s.SetCellContents(randomName(rand), randomFormula(rand));
        //                        break;
        //                }
        //            }
        //            catch (CircularException)
        //            {
        //            }
        //        }
        //        ISet<string> set = new HashSet<string>(s.GetNamesOfAllNonemptyCells());
        //        Assert.AreEqual(size, set.Count);
        //    }

        //    /// <summary>
        //    /// Generates a random cell name with a capital letter and number between 1 - 99
        //    /// </summary>
        //    /// <param name="rand"></param>
        //    /// <returns></returns>
        //    private string randomName(Random rand)
        //    {
        //        return "ABCDEFGHIJKLMNOPQRSTUVWXYZ".Substring(rand.Next(26), 1) + (rand.Next(99) + 1);
        //    }

        //    /// <summary>
        //    /// Generates a random Formula
        //    /// </summary>
        //    /// <param name="rand"></param>
        //    /// <returns></returns>
        //    private string randomFormula(Random rand)
        //    {
        //        string f = randomName(rand);
        //        for (int i = 0; i < 10; i++)
        //        {
        //            switch (rand.Next(4))
        //            {
        //                case 0:
        //                    f += "+";
        //                    break;
        //                case 1:
        //                    f += "-";
        //                    break;
        //                case 2:
        //                    f += "*";
        //                    break;
        //                case 3:
        //                    f += "/";
        //                    break;
        //            }
        //            switch (rand.Next(2))
        //            {
        //                case 0:
        //                    f += 7.2;
        //                    break;
        //                case 1:
        //                    f += randomName(rand);
        //                    break;
        //            }
        //        }
        //        return f;
        //    }

        //===========================================================
        //====================  Old Tests  ==========================
        //===========================================================

        /// <summary>
        /// Verifies that after saving a spreadsheet with a numeric cell,
        /// a string cell, and a formula cell, we can load it back
        /// and the contents/values remain correct.
        /// </summary>
        [TestMethod]
        public void SaveAndLoad_SimpleCells_RetainData()
        {
            Spreadsheet ss = new Spreadsheet();
            ss.SetContentsOfCell("A1", "42.0");       
            ss.SetContentsOfCell("B2", "Hello World"); 
            ss.SetContentsOfCell("C3", "=A1+5");       

            string path = "TestSpreadsheet1.json";
            if (File.Exists(path))
            {
                File.Delete(path);
            }

            ss.Save(path);
            Spreadsheet ss2 = new Spreadsheet(path);

            Assert.AreEqual("42", ss2.GetCellContents("A1").ToString());
            Assert.AreEqual("Hello World", ss2.GetCellContents("B2").ToString());
            Assert.AreEqual("A1+5", ss2.GetCellContents("C3").ToString());
            Assert.AreEqual(47.0, (double)ss2.GetCellValue("C3"));
        }

        /// <summary>
        /// Verifies that constructing a Spreadsheet with a bad path
        /// causes a SpreadsheetReadWriteException (path doesn't exist).
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(SpreadsheetReadWriteException))]
        public void SaveAndLoad_SimpleCells_RetainData_Error1()
        {
            Spreadsheet ss = new Spreadsheet();
            ss.SetContentsOfCell("A1", "42.0");
            ss.SetContentsOfCell("B2", "Hello World");
            ss.SetContentsOfCell("C3", "=A1+5");

            string path = "TestSpreadsheet2.json";
            if (File.Exists(path))
            {
                File.Delete(path);
            }
            ss.Save(path);

            string path2 = "abd";
            Spreadsheet ss2 = new Spreadsheet(path2);
        }

        /// <summary>
        /// Tests loading "null" (literally the string "null") from a file,
        /// which should fail deserialization and trigger a SpreadsheetReadWriteException.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(SpreadsheetReadWriteException))]
        public void SaveAndLoad_SimpleCells_RetainData_Empty_String()
        {
            string path = "TestSpreadsheet9.json";
            string badJson = "null";

            File.WriteAllText(path, badJson);

            Spreadsheet ss2 = new Spreadsheet(path);
        }

        /// <summary>
        /// Tests loading an empty JSON object (or some invalid structure),
        /// which should not contain "Cells" and thus throw an exception.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(SpreadsheetReadWriteException))]
        public void SaveAndLoad_SimpleCells_RetainData_Error2()
        {
            string path = "TestSpreadsheet4.json";
            string badJson = @"{
 
}   
            ";

            File.WriteAllText(path, badJson);

            Spreadsheet ss2 = new Spreadsheet(path);
        }

        /// <summary>
        /// Tests loading a JSON that has a top-level key "cas" instead of "Cells",
        /// which should not satisfy 'data.ContainsKey("Cells")'.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(SpreadsheetReadWriteException))]
        public void SaveAndLoad_SimpleCells_RetainData_Error3()
        {
            string path = "TestSpreadsheet5.json";
            string badJson = @"{
    ""cas"": {
        ""A1"": {
            ""StringForm"": ""42""
        },
        ""B2"": {
            ""StringForm"": ""Hello World""
        },
        ""C3"": {
            ""StringForm"": ""=A1\u002B5""
        }
    }
}
            ";

            File.WriteAllText(path, badJson);

            Spreadsheet ss = new Spreadsheet(path);
        }

        /// <summary>
        /// Tests another variation of missing "Cells" by using "cass".
        /// This again triggers the invalid file format exception.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(SpreadsheetReadWriteException))]
        public void SaveAndLoad_SimpleCells_RetainData_Error4()
        {
            string path = "TestSpreadsheet6.json";
            string badJson = @"{
    ""cass"": {

    }
}
            ";

            File.WriteAllText(path, badJson);

            Spreadsheet ss = new Spreadsheet(path);
        }

        /// <summary>
        /// Tests deserialization with "[]" which is a valid JSON array
        /// but not a valid object for our expected structure => leads to data==null.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(SpreadsheetReadWriteException))]
        public void SaveAndLoad_SimpleCells_RetainData_Error5()
        {
            string path = "TestSpreadsheet7.json";
            File.WriteAllText(path, "[]");

            Spreadsheet ss = new Spreadsheet(path);
        }

        /// <summary>
        /// Tests that loading a file missing the "Cells" key
        /// specifically triggers SpreadsheetReadWriteException.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(SpreadsheetReadWriteException))]
        public void Load_NoCellsKey_Throws()
        {
            string filename = "NoCellsKey.json";
            File.WriteAllText(filename, @"{ ""SomeOtherKey"": {} }");

            Spreadsheet ss = new Spreadsheet(filename);
        }

        /// <summary>
        /// Tests that attempting to save invalid cell content
        /// (forcing an unknown object via reflection) throws an exception.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(SpreadsheetReadWriteException))]
        public void Save_InvalidCellContent_ThrowsSpreadsheetReadWriteException()
        {
            Spreadsheet ss = new Spreadsheet();
            string path = "InvalidCellContent.json";
            if (File.Exists(path))
            {
                File.Delete(path);
            }

            FieldInfo? cellsField = typeof(Spreadsheet).GetField("cells", BindingFlags.NonPublic | BindingFlags.Instance);

            Assert.IsNotNull(cellsField, "Could not find the 'cells' field via reflection.");

            var cellsDict = (Dictionary<string, object>)cellsField.GetValue(ss)!;

            cellsDict["A1"] = new object();

            ss.Save(path);
        }

        /// <summary>
        /// Verifies that referencing an invalid variable name
        /// in a formula triggers an exception during Save or Load.
        /// This test sets a formula "=A1A+5" which is presumably invalid
        /// if your code can't parse 'A1A' as a valid reference.
        /// Then tries to load from an invalid path, also expecting an exception.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(SpreadsheetReadWriteException))]
        public void SetContentOfCell_Error1()
        {
            Spreadsheet ss = new Spreadsheet();
            ss.SetContentsOfCell("A1", "42.0");
            ss.SetContentsOfCell("B2", "Hello World");
            ss.SetContentsOfCell("C3", "=A1A+5");

            string path = "TestSpreadsheet2.json";
            if (File.Exists(path))
            {
                File.Delete(path);
            }
            ss.Save(path);

            string path2 = "abd";
            Spreadsheet ss2 = new Spreadsheet(path2);
        }

        /// <summary>
        /// Checking an invalid cell name "B1B" in a call to GetCellValue.
        /// This is supposed to throw InvalidNameException because "B1B"
        /// doesn't match your valid name pattern.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(InvalidNameException))]
        public void GetCellValue_Error1()
        {
            Spreadsheet ss = new Spreadsheet();
            ss.SetContentsOfCell("A1", "5");
            ss.SetContentsOfCell("B1", "A1");

            _ = ss.GetCellValue("B1B");
        }

        /// <summary>
        /// Checks that dividing by zero in a formula
        /// yields a FormulaError, not an exception.
        /// </summary>
        [TestMethod]
        public void GetCellValue_Error2()
        {
            Spreadsheet ss = new Spreadsheet();
            ss.SetContentsOfCell("A1", "5");
            ss.SetContentsOfCell("B1", "= A1 / 0");

            var valueB1 = ss.GetCellValue("B1");

            Assert.IsTrue(valueB1 is FormulaError);
        }

        /// <summary>
        /// Demonstrates that if a cell is just a plain string,
        /// then GetCellValue returns that string.
        /// </summary>
        [TestMethod]
        public void GetCellValue_Error3()
        {
            Spreadsheet ss = new Spreadsheet();
            ss.SetContentsOfCell("A1", "Hello");

            object value = ss.GetCellValue("A1");

            Assert.IsInstanceOfType(value, typeof(string));
            Assert.AreEqual("Hello", (string)value);
        }

        /// <summary>
        /// Same scenario as above, just verifying that a
        /// non-numeric cell indeed returns the original string
        /// from GetCellValue.
        /// </summary>
        [TestMethod]
        public void IsNotValid()
        {
            Spreadsheet ss = new Spreadsheet();
            ss.SetContentsOfCell("A1", "Hello");

            object value = ss.GetCellValue("A1");

            Assert.IsInstanceOfType(value, typeof(string));
            Assert.AreEqual("Hello", (string)value);
        }

        /// <summary>
        /// Tests the indexer property (this[string name])
        /// for a valid cell containing "Hello".
        /// It should return that same string as the value.
        /// </summary>
        [TestMethod]
        public void Indexer_ValidCell_ReturnsCorrectValue()
        {
            Spreadsheet ss = new Spreadsheet();
            ss.SetContentsOfCell("A1", "Hello");

            object val = ss["A1"];

            Assert.IsInstanceOfType(val, typeof(string));
            Assert.AreEqual("Hello", (string)val);
        }

        /// <summary>
        /// Tests the indexer for a cell containing a number "1",
        /// so the indexer should return a double value 1.0.
        /// </summary>
        [TestMethod]
        public void Indexer_ValidCell_ReturnsCorrectValue2()
        {
            Spreadsheet ss = new Spreadsheet();
            ss.SetContentsOfCell("A1", "1");

            object val = ss["A1"];

            Assert.IsInstanceOfType(val, typeof(double));
            Assert.AreEqual(1.0, val);
        }

        /// <summary>
        /// Tests the indexer for a formula "= 1 + 1",
        /// which should evaluate to 2.0 as a double.
        /// </summary>
        [TestMethod]
        public void Indexer_ValidCell_ReturnsCorrectValue3()
        {
            Spreadsheet ss = new Spreadsheet();
            ss.SetContentsOfCell("A1", "= 1 + 1");

            object val = ss["A1"];

            Assert.IsInstanceOfType(val, typeof(double));
            Assert.AreEqual(2.0, val);
        }

        /// <summary>
        /// Ensures GetCellContents returns "" (an empty string)
        /// when asking about a cell that hasn't been set.
        /// </summary>
        [TestMethod]
        public void GetCellContentsTest()
        {
            Spreadsheet ss = new Spreadsheet();
            ss.SetContentsOfCell("A1", "= 1 + 1");

            object val = ss.GetCellContents("B2");

            Assert.IsInstanceOfType(val, typeof(string));
            Assert.AreEqual("", val);
        }

        /// <summary>
        /// Ensures GetNamesOfAllNonemptyCells includes all cells
        /// that have been set to something non-empty.
        /// </summary>
        [TestMethod]
        public void GetAllKeys()
        {
            Spreadsheet ss = new Spreadsheet();
            ss.SetContentsOfCell("A1", "= 1 + 1");
            ss.SetContentsOfCell("B2", "1");
            ss.SetContentsOfCell("C3", "Hello");

            var test = ss.GetNamesOfAllNonemptyCells();

            Assert.IsTrue(test.Contains("A1"));
            Assert.IsTrue(test.Contains("B2"));
            Assert.IsTrue(test.Contains("C3"));
        }

        /// <summary>
        /// Tests a scenario that creates a circular dependency:
        /// A1 depends on B2, B2 then is replaced with a formula
        /// referencing A1 => CircularException.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(CircularException))]
        public void SetCellCircular1()
        {
            Spreadsheet ss = new Spreadsheet();

            ss.SetContentsOfCell("A1", "= B2 + 1");
            ss.SetContentsOfCell("B2", "1");
            ss.SetContentsOfCell("B2", "= A1 + 2");

            object val = ss.GetNamesOfAllNonemptyCells();

            Assert.Equals("B2", 1.0);
        }

        /// <summary>
        /// Another test for circular dependencies.
        /// A1 -> B2 -> A1 leads to a cycle => CircularException.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(CircularException))]
        public void SetCellCircular2()
        {
            Spreadsheet ss = new Spreadsheet();
            ss.SetContentsOfCell("A1", "= B2 + 1");
            ss.SetContentsOfCell("B2", "= A1 + 2");

            object val = ss.GetNamesOfAllNonemptyCells();

            Assert.Equals(ss.GetCellContents("B2"), "");
        }

        /// <summary>
        /// Verifies that setting a cell to an empty string
        /// effectively removes it from the set of non-empty cells.
        /// </summary>
        [TestMethod]
        public void Input_ValueIsAEmptyString()
        {
            Spreadsheet ss = new Spreadsheet();
            ss.SetContentsOfCell("A1", "= B2 + 1");
            ss.SetContentsOfCell("B2", "1");

            ss.SetContentsOfCell("B2", "");

            var val = ss.GetNamesOfAllNonemptyCells();

            Assert.IsFalse(val.Contains("B2"));
        }

        /// <summary>
        /// Tests that dependencies for B2 are removed if we overwrite the cell
        /// with a plain string, so no formula references remain.
        /// But the cell is still non-empty as a string.
        /// </summary>
        [TestMethod]
        public void RemoveTheDependency()
        {
            Spreadsheet ss = new Spreadsheet();

            ss.SetContentsOfCell("A1", "4");
            ss.SetContentsOfCell("B2", "= C1 + D1 + A1");
            ss.SetContentsOfCell("C1", "2");
            ss.SetContentsOfCell("D1", "3");
            ss.SetContentsOfCell("B2", "Hello");

            var val = ss.GetNamesOfAllNonemptyCells();

            Assert.IsTrue(val.Contains("A1"));
            Assert.IsTrue(val.Contains("B2"));
            Assert.IsTrue(val.Contains("C1"));
            Assert.IsTrue(val.Contains("D1"));
        }

    }

}
