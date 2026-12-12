using Academy.Components.Pages.GroupPages;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Academy.Tests;

[TestClass]
public class WeekTests
{
    [TestMethod]
    public void ToString_MonWedFri_ListsThoseDays()
    {
        Assert.AreEqual("Пн,Ср,Пт", new Week(21).ToString());
    }

    [TestMethod]
    public void ToString_AllDays_ListsSevenDays()
    {
        Assert.AreEqual("Пн,Вт,Ср,Чт,Пт,Сб,Вс", new Week(127).ToString());
    }

    [TestMethod]
    public void ToString_NoDays_IsEmpty()
    {
        Assert.AreEqual("", new Week(0).ToString());
    }
}
