/**************************************************************************************
 * Version                      Date                                   Name                                          Description
 * *************************************************************************************
  0.1                          28-02-2023                            Girish Kundar                              Modified:CB-923 :  Accessing Shasl API's Logs added
                                                                                                                                                                           and changed he Send() method logic to call CIAM api.
****************************************************************************************/
namespace App.CiamAuthentication.ApiHelper
{
    public class HeaderData
    {
        public string Name { get; private set; }

        public string[] Values { get; private set; }

        public HeaderData(string name, params string[] values) : this(false, name, values)
        {

        }

        internal HeaderData(bool isResponseHeader, string name, params string[] values)
        {
            if (string.IsNullOrEmpty(name))
                throw new ArgumentException("name for header cannot be null or empty.");
            if ((values?.Length ?? 0) == 0)
                throw new ArgumentException($"Atleast 1 value should be present for header '{name}'.");
            if (!isResponseHeader && values.All(v => string.IsNullOrWhiteSpace(v)))
                throw new ArgumentException($"value elements for header '{name}' cannot be null or empty.");
            Name = name;
            Values = values;
        }
    }
}
