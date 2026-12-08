static class Badge
{
    public static string Print(int? id, string? name, string? department)
    {
        if (name == null)
            return "";

        if (department == null)
        {
            if (id == null)
                return $"{name} - OWNER";

            return $"[{id}] - {name} - OWNER";
        }

        string upper = department.ToUpper();

        if (id == null)
            return $"{name} - {upper}";

        return $"[{id}] - {name} - {upper}";
    }
}