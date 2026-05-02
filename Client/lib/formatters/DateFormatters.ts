export const formatDateTimeToDate = (date: Date | string) => {
	const { locale } = useI18n();

	const dateToFormat = typeof date === "string"
		? new Date(date)
		: date;

	return dateToFormat.toLocaleDateString(locale.value);
};