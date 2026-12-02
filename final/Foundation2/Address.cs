class Address
{
    private string _street;
    private string _city;
    private string _state;
    private string _country;

    private string USA = "USA";

    public Address(string street, string city, string state, string country)
    {
        _street = street;
        _city = city;
        _state = state;
        _country = country;
    }

    public bool IsCountryUSA()
    {
        if (_country == USA)
        {
            return true;
        }
        else
        {
            return false;        
        }
    }

    public string FormatAddress()
    {
        return $"{_street}, {_city}\n{_state}, {_country}";
    }

}