public static class LineUp
{
    public static string Format(string name, int number)
{
    int lastTwo = number % 100;
    int lastOne = number % 10;

    string ordinal = (lastTwo >= 11 && lastTwo <= 13)
        ? "th"
        : lastOne switch
        {
            1 => "st",
            2 => "nd",
            3 => "rd",
            _ => "th"
        };

    return $"{name}, you are the {number}{ordinal} customer we serve today. Thank you!";
}
}
