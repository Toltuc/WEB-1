namespace Academy.Components.Pages.LessonPages
{
	//Вспомогательные функции для работы с учебными днями группы.
	//Учебные дни хранятся битовой маской 'learning_days': бит 0 - Пн, бит 1 - Вт, ... бит 6 - Вс (см. GroupPages/Week.cs).
	public static class LearningCalendar
	{
		//Номер дня недели, начиная с понедельника (Пн = 0 ... Вс = 6):
		public static int DayIndex(DayOfWeek day) => ((int)day + 6) % 7;

		public static bool IsLearningDay(int learning_days, DateOnly date) =>
			(learning_days & (1 << DayIndex(date.DayOfWeek))) != 0;

		//Ближайший учебный день СТРОГО после 'date'. Если учебные дни не заданы - следующий день.
		public static DateOnly NextLearningDate(int learning_days, DateOnly date)
		{
			if ((learning_days & 0x7F) == 0) return date.AddDays(1);
			DateOnly next = date.AddDays(1);
			while (!IsLearningDay(learning_days, next)) next = next.AddDays(1);
			return next;
		}

		//Учебный день, начиная с 'date' включительно:
		public static DateOnly FirstLearningDate(int learning_days, DateOnly date) =>
			IsLearningDay(learning_days, date) || (learning_days & 0x7F) == 0 ? date : NextLearningDate(learning_days, date);
	}
}
