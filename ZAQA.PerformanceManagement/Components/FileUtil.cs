using Microsoft.JSInterop;
using System.Text.Json;
using System.Xml.Serialization;

namespace ZAQA.PerformanceManagement.Components
{
    public static class FileUtil
    {
        public static ValueTask<object> SaveAs(this IJSRuntime js, string filename, byte[] data)
         => js.InvokeAsync<object>(
             "saveAsFile",
             filename,
             Convert.ToBase64String(data));

        public static string SerializeObject<T>(this T toSerialize)
        {
            XmlSerializer xmlSerializer = new XmlSerializer(toSerialize.GetType());

            using (StringWriter textWriter = new StringWriter())
            {
                xmlSerializer.Serialize(textWriter, toSerialize);
                return textWriter.ToString();
            }
        }

        public static T DeserializeJson<T>(this string toDeserialize, JsonSerializerOptions options = null)
        {
            return JsonSerializer.Deserialize<T>(toDeserialize, options);
        }

        public static string SerializeJson<T>(this T toSerialize, JsonSerializerOptions options = null)
        {
            return JsonSerializer.Serialize<T>(toSerialize, options);
        }
    }
}
