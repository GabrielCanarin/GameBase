namespace GameBase.Database
{
    // Id convention shared by DatabaseValidator and Definition.OnValidate:
    // "module.name_snake" — lowercase letters, digits and underscores, exactly one dot.
    public static class DefinitionId
    {
        public const string Format = "module.name_snake (lowercase letters, digits and underscores, exactly one dot, ex.: health.dummy)";

        public static bool IsValid(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return false;
            }

            int dotIndex = -1;
            for (int i = 0; i < id.Length; i++)
            {
                char c = id[i];
                if (c == '.')
                {
                    if (dotIndex >= 0)
                    {
                        return false;
                    }

                    dotIndex = i;
                    continue;
                }

                bool allowed = (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '_';
                if (!allowed)
                {
                    return false;
                }
            }

            return dotIndex > 0 && dotIndex < id.Length - 1;
        }
    }
}
