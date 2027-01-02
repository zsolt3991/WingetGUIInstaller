using System.Reflection;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;

namespace WingetHelper.Decoders;

internal static partial class ObjectDataDecoder
{
    private const string LineSplitRegexFormat = @"^\s*(?<key>[a-zA-z|\d].+?)(\:{1}){1}\s*(?<value>.*?)$";
    private const int IndentSize = 2;

    [GeneratedRegex(LineSplitRegexFormat)]
    private static partial Regex LineSplitRegex();
    internal static TObject DeserializeObject<TObject>(IEnumerable<string> dataLines) where TObject : class
    {
        object? deserializedObject = DeserializeObject(typeof(TObject), dataLines, 0, out int _);
        return deserializedObject as TObject
            ?? throw new InvalidOperationException($"Could not deserialize {typeof(TObject).Name}.");
    }

    private static object DeserializeObject(Type targetType, IEnumerable<string> dataLines, int nestingLevel, out int consumedLines)
    {
        object retVal = Activator.CreateInstance(targetType)
            ?? throw new InvalidOperationException($"Could not create an instance of {targetType.Name}.");
        int expectedIndentation = IndentSize * nestingLevel;
        int i = 0;

        for (i = 0; i < dataLines.Count(); i++)
        {
            string line = dataLines.ElementAt(i);
            int lineIndent = line.Length - line.TrimStart().Length;
            Match match = LineSplitRegex().Match(line);

            // Reached a line containing a property
            if (match.Success)
            {
                string currentKeyword = match.Groups["key"].Value;
                string currentValueText = match.Groups["value"].Value;

                // Reached a line which contains a less indented property
                if (lineIndent < expectedIndentation)
                {
                    break;
                }

                PropertyInfo? currentProperty = GetPropertyForName(targetType, currentKeyword);
                if (currentProperty is not null)
                {
                    if (currentProperty.PropertyType == typeof(string))
                    {
                        var content = dataLines.Skip(i + 1).ToList();
                        // Append the current line without the property identifier
                        content.Insert(0, currentValueText);
                        currentProperty.SetValue(retVal, DeserializeString(
                            content, nestingLevel + 1, out int internalConsumed));
                        i += internalConsumed;
                    }
                    else
                    {
                        Type[] propertyTypeInterfaces = currentProperty.PropertyType.GetInterfaces();
                        bool isCollection = Array.Exists(propertyTypeInterfaces, x => x.IsGenericType && x.GetGenericTypeDefinition() == typeof(IList<>));
                        if (isCollection)
                        {
                            Type? collectionType = Array.Find(propertyTypeInterfaces, x => x.IsGenericType && x.GetGenericTypeDefinition() == typeof(IList<>))?
                                .GetGenericArguments()[0];

                            if (collectionType == typeof(string))
                            {
                                currentProperty.SetValue(retVal, DeserializeStringList(
                                    dataLines.Skip(i + 1).ToList(), nestingLevel + 1,
                                    out int internalConsumed));
                            }
                            else
                            {
                                currentProperty.SetValue(retVal, default);
                                // Only string lists are supported as of now
                                continue;
                            }
                        }
                        else
                        {
                            currentProperty.SetValue(retVal, DeserializeObject(
                                currentProperty.PropertyType, dataLines.Skip(i + 1).ToList(),
                                nestingLevel + 1, out int internalConsumed));
                            i += internalConsumed;
                        }
                    }
                }
            }
        }

        consumedLines = i;
        return retVal;
    }

    private static List<string> DeserializeStringList(IEnumerable<string> dataLines, int nestingLevel,
        out int consumedLines)
    {
        var accumulator = new List<string>();
        int expectedIndentation = IndentSize * nestingLevel;
        int i;
        for (i = 0; i < dataLines.Count(); i++)
        {
            string line = dataLines.ElementAt(i);
            int lineIndent = line.Length - line.TrimStart().Length;

            // Reached the end of indented value
            if (lineIndent < expectedIndentation)
            {
                break;
            }
            if (!string.IsNullOrEmpty(line))
            {
                accumulator.Add(line.Trim());
            }
        }
        consumedLines = i;
        return accumulator;
    }

    private static string DeserializeString(IEnumerable<string> dataLines, int nestingLevel, out int consumedLines)
    {
        var accumulator = new List<string>();
        int expectedIndentation = IndentSize * nestingLevel;
        int i;
        accumulator.Add(dataLines.ElementAt(0));
        for (i = 1; i < dataLines.Count(); i++)
        {
            string line = dataLines.ElementAt(i);
            int lineIndent = line.Length - line.TrimStart().Length;

            // Reached the end of indented value
            if (lineIndent < expectedIndentation)
            {
                break;
            }

            accumulator.Add(line);
        }
        consumedLines = i - 1;
        return string.Join(Environment.NewLine, accumulator);
    }

    private static PropertyInfo? GetPropertyForName(Type type, string name)
    {
        foreach (PropertyInfo prop in type.GetProperties())
        {
            if (prop.Name == name)
            {
                return prop;
            }

            DataMemberAttribute? dataMemberAttribute = prop.GetCustomAttribute<DataMemberAttribute>();
            if (dataMemberAttribute is not null && dataMemberAttribute.Name == name)
            {
                return prop;
            }
        }
        return null;
    }
}
