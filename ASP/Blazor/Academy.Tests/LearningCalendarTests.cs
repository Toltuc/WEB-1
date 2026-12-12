using Academy.Components.Pages.LessonPages;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Academy.Tests;

[TestClass]
public class LearningCalendarTests
{
    // Учебные дни: Пн, Ср, Пт = биты 0, 2, 4 = 1 + 4 + 16 = 21
    private const int MonWedFri = 21;

    // 2027-01-04 - понедельник
    private static readonly DateOnly Monday = new(2027, 1, 4);

    [TestMethod]
    public void DayIndex_MondayIsZero_SundayIsSix()
    {
        Assert.AreEqual(0, LearningCalendar.DayIndex(DayOfWeek.Monday));
        Assert.AreEqual(6, LearningCalendar.DayIndex(DayOfWeek.Sunday));
    }

    [TestMethod]
    public void IsLearningDay_MatchesBitmask()
    {
        Assert.IsTrue(LearningCalendar.IsLearningDay(MonWedFri, Monday));                 // Пн
        Assert.IsFalse(LearningCalendar.IsLearningDay(MonWedFri, Monday.AddDays(1)));     // Вт
        Assert.IsTrue(LearningCalendar.IsLearningDay(MonWedFri, Monday.AddDays(4)));      // Пт
        Assert.IsFalse(LearningCalendar.IsLearningDay(MonWedFri, Monday.AddDays(5)));     // Сб
    }

    [TestMethod]
    public void NextLearningDate_IsStrictlyAfterGivenDate()
    {
        // После понедельника следующий учебный день - среда
        Assert.AreEqual(Monday.AddDays(2), LearningCalendar.NextLearningDate(MonWedFri, Monday));
        // После пятницы - понедельник (через выходные)
        Assert.AreEqual(Monday.AddDays(7), LearningCalendar.NextLearningDate(MonWedFri, Monday.AddDays(4)));
    }

    [TestMethod]
    public void NextLearningDate_NoLearningDays_ReturnsNextDay()
    {
        Assert.AreEqual(Monday.AddDays(1), LearningCalendar.NextLearningDate(0, Monday));
    }

    [TestMethod]
    public void FirstLearningDate_ReturnsSameDate_WhenItIsLearningDay()
    {
        Assert.AreEqual(Monday, LearningCalendar.FirstLearningDate(MonWedFri, Monday));
    }

    [TestMethod]
    public void FirstLearningDate_SkipsToNextLearningDay_WhenNot()
    {
        // Вторник не учебный - первый учебный день среда
        Assert.AreEqual(Monday.AddDays(2), LearningCalendar.FirstLearningDate(MonWedFri, Monday.AddDays(1)));
    }

    [TestMethod]
    public void FirstLearningDate_NoLearningDays_ReturnsSameDate()
    {
        Assert.AreEqual(Monday.AddDays(1), LearningCalendar.FirstLearningDate(0, Monday.AddDays(1)));
    }
}
