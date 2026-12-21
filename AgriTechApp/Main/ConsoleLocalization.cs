namespace AgriTechApp.Main;

public enum ConsoleLanguage
{
    English,
    Tamil
}

public sealed class ConsoleLocalization
{
    private static readonly IReadOnlyDictionary<string, string> TamilTranslations = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["=== AgriTech Farm-to-Market ==="] = "=== அக்ரிடெக்: பண்ணையிலிருந்து சந்தைக்கு ===",
        ["1. Register farmer"] = "1. விவசாயியைப் பதிவு செய்யவும்",
        ["2. Register plot"] = "2. நிலத்தைப் பதிவு செய்யவும்",
        ["3. Register crop"] = "3. பயிரைப் பதிவு செய்யவும்",
        ["4. Register buyer"] = "4. வாங்குபவரைப் பதிவு செய்யவும்",
        ["5. Plan crop cycle"] = "5. பயிர் சுழற்சியைத் திட்டமிடவும்",
        ["6. Mark cycle as sown"] = "6. பயிர் விதைக்கப்பட்டதாகக் குறிக்கவும்",
        ["7. Log input usage"] = "7. விவசாய இடுபொருள் பயன்பாட்டைப் பதிவு செய்யவும்",
        ["8. Record harvest"] = "8. அறுவடையைப் பதிவு செய்யவும்",
        ["9. List produce lot"] = "9. விளைபொருள் தொகுதியைப் பட்டியலிடவும்",
        ["10. Record sale"] = "10. விற்பனையைப் பதிவு செய்யவும்",
        ["11. R1 - Yield per acre"] = "11. R1 - ஏக்கருக்கான விளைச்சல்",
        ["12. R2 - Cost versus revenue per cycle"] = "12. R2 - சுழற்சிக்கான செலவு மற்றும் வருவாய்",
        ["13. R3 - Most profitable crops"] = "13. R3 - அதிக லாபமளிக்கும் பயிர்கள்",
        ["14. View records and IDs"] = "14. பதிவுகள் மற்றும் எண்களைக் காண்க",
        ["15. Register farm input"] = "15. விவசாய இடுபொருளைப் பதிவு செய்யவும்",
        ["16. Market price insights"] = "16. சந்தை விலை விவரங்கள்",
        ["17. Switch language (English/Tamil)"] = "17. மொழியை மாற்றவும் (ஆங்கிலம்/தமிழ்)",
        ["0. Exit"] = "0. வெளியேறவும்",
        ["Choose an option: "] = "ஒரு விருப்பத்தைத் தேர்ந்தெடுக்கவும்: ",
        ["Language changed to Tamil."] = "மொழி தமிழாக மாற்றப்பட்டது.",
        ["Language changed to English."] = "மொழி ஆங்கிலமாக மாற்றப்பட்டது.",
        ["Goodbye."] = "சென்று வருகிறேன்.",
        ["Unable to complete operation: {0}"] = "செயலை முடிக்க முடியவில்லை: {0}",
        ["Database operation failed: {0}"] = "தரவுத்தளச் செயல் தோல்வியடைந்தது: {0}",
        ["Configuration error: {0}"] = "அமைப்புப் பிழை: {0}",
        ["Farmer name: "] = "விவசாயியின் பெயர்: ",
        ["Phone: "] = "தொலைபேசி எண்: ",
        ["Address: "] = "முகவரி: ",
        ["Farmer registered with ID {0}."] = "விவசாயி பதிவு செய்யப்பட்டார். பதிவு எண்: {0}.",
        ["Farmer ID: "] = "விவசாயி எண்: ",
        ["Plot name: "] = "நிலத்தின் பெயர்: ",
        ["Area in acres: "] = "ஏக்கரில் பரப்பளவு: ",
        ["Location: "] = "இடம்: ",
        ["Plot registered with ID {0}."] = "நிலம் பதிவு செய்யப்பட்டது. பதிவு எண்: {0}.",
        ["Crop name: "] = "பயிரின் பெயர்: ",
        ["Crop type: "] = "பயிர் வகை: ",
        ["Crop registered with ID {0}."] = "பயிர் பதிவு செய்யப்பட்டது. பதிவு எண்: {0}.",
        ["Buyer name: "] = "வாங்குபவரின் பெயர்: ",
        ["Buyer registered with ID {0}."] = "வாங்குபவர் பதிவு செய்யப்பட்டார். பதிவு எண்: {0}.",
        ["Cycle start date (yyyy-MM-dd): "] = "பயிர் சுழற்சி தொடங்கும் தேதி (yyyy-MM-dd): ",
        ["Expected harvest date (yyyy-MM-dd): "] = "எதிர்பார்க்கப்படும் அறுவடை தேதி (yyyy-MM-dd): ",
        ["Crop cycle planned with ID {0}."] = "பயிர் சுழற்சி திட்டமிடப்பட்டது. எண்: {0}.",
        ["Cycle ID: "] = "பயிர் சுழற்சி எண்: ",
        ["Crop cycle marked as sown."] = "பயிர் விதைக்கப்பட்டதாகக் குறிக்கப்பட்டது.",
        ["Input ID: "] = "இடுபொருள் எண்: ",
        ["Quantity used: "] = "பயன்படுத்திய அளவு: ",
        ["Cost: "] = "செலவு: ",
        ["Usage date (yyyy-MM-dd): "] = "பயன்படுத்திய தேதி (yyyy-MM-dd): ",
        ["Input usage recorded with ID {0}."] = "இடுபொருள் பயன்பாடு பதிவு செய்யப்பட்டது. எண்: {0}.",
        ["Harvest date (yyyy-MM-dd): "] = "அறுவடை தேதி (yyyy-MM-dd): ",
        ["Harvested quantity: "] = "அறுவடை அளவு: ",
        ["Harvest recorded."] = "அறுவடை பதிவு செய்யப்பட்டது.",
        ["Quantity to list: "] = "பட்டியலிட வேண்டிய அளவு: ",
        ["Reserve price per unit: "] = "ஒரு அலகுக்கான குறைந்தபட்ச விலை: ",
        ["Produce lot listed with ID {0}."] = "விளைபொருள் தொகுதி பட்டியலிடப்பட்டது. எண்: {0}.",
        ["Lot ID: "] = "தொகுதி எண்: ",
        ["Buyer ID: "] = "வாங்குபவர் எண்: ",
        ["Quantity sold: "] = "விற்ற அளவு: ",
        ["Sale price per unit: "] = "ஒரு அலகின் விற்பனை விலை: ",
        ["Commission rate (%): "] = "கமிஷன் விகிதம் (%): ",
        ["Sale date (yyyy-MM-dd): "] = "விற்பனை தேதி (yyyy-MM-dd): ",
        ["Sale recorded with ID {0}."] = "விற்பனை பதிவு செய்யப்பட்டது. எண்: {0}.",
        ["Crop cycle marked as sown."] = "பயிர் சுழற்சி விதைக்கப்பட்டதாகக் குறிக்கப்பட்டது.",
        ["No sales are available for market price analysis."] = "சந்தை விலை ஆய்வுக்கான விற்பனைப் பதிவுகள் இல்லை.",
        ["Choose one of the listed menu options."] = "பட்டியலில் உள்ள விருப்பங்களில் ஒன்றைத் தேர்ந்தெடுக்கவும்.",
        ["--- View records and IDs ---"] = "--- பதிவுகள் மற்றும் எண்களைக் காண்க ---",
        ["1. Farmers"] = "1. விவசாயிகள்",
        ["2. Plots"] = "2. நிலங்கள்",
        ["3. Crops"] = "3. பயிர்கள்",
        ["4. Inputs (including restricted status)"] = "4. இடுபொருட்கள் (கட்டுப்பாட்டு நிலை உட்பட)",
        ["5. Buyers"] = "5. வாங்குபவர்கள்",
        ["6. Crop cycles"] = "6. பயிர் சுழற்சிகள்",
        ["7. Produce lots"] = "7. விளைபொருள் தொகுதிகள்",
        ["8. Input usage history"] = "8. இடுபொருள் பயன்பாட்டு வரலாறு",
        ["9. Sales history"] = "9. விற்பனை வரலாறு",
        ["0. Return to main menu"] = "0. முதன்மை மெனுவுக்குத் திரும்பவும்",
        ["Choose records to view: "] = "காண வேண்டிய பதிவைத் தேர்ந்தெடுக்கவும்: ",
        ["No records found."] = "பதிவுகள் எதுவும் இல்லை.",
        ["ID {0}: {1} | {2}"] = "எண் {0}: {1} | {2}",
        ["Input name: "] = "இடுபொருளின் பெயர்: ",
        ["Input type: "] = "இடுபொருள் வகை: ",
        ["Is this input restricted? (y/n): "] = "இந்த இடுபொருள் கட்டுப்படுத்தப்பட்டதா? (y/n அல்லது ஆம்/இல்லை): ",
        ["Input registered with ID {0}."] = "இடுபொருள் பதிவு செய்யப்பட்டது. எண்: {0}.",
        ["{0}: yield {1}, yield/acre {2}"] = "{0}: விளைச்சல் {1}, ஏக்கருக்கான விளைச்சல் {2}",
        ["Cycle {0} ({1}): cost {2:C}, revenue {3:C}"] = "சுழற்சி {0} ({1}): செலவு {2:C}, வருவாய் {3:C}",
        ["{0}: profit {1:C} (cost {2:C}, revenue {3:C}, commission {4:C})"] = "{0}: லாபம் {1:C} (செலவு {2:C}, வருவாய் {3:C}, கமிஷன் {4:C})",
        ["No crop profitability data is available."] = "பயிர் லாபத்திறன் தரவு எதுவும் இல்லை.",
        ["{0}: average sale price {1:C}, highest sale price {2:C} (buyer: {3}), quantity sold {4}"] = "{0}: சராசரி விற்பனை விலை {1:C}, அதிகபட்ச விற்பனை விலை {2:C} (வாங்குபவர்: {3}), விற்ற அளவு {4}",
        ["Enter a valid whole number."] = "சரியான முழு எண்ணை உள்ளிடவும்.",
        ["Enter a valid decimal number using '.' as the decimal separator."] = "சரியான தசம எண்ணை உள்ளிடவும்; தசமப் பிரிப்பானாக '.' பயன்படுத்தவும்.",
        ["Enter y/yes or n/no."] = "y/yes அல்லது n/no அல்லது ஆம்/இல்லை என உள்ளிடவும்.",
        ["Enter a valid date in yyyy-MM-dd format."] = "தேதியை yyyy-MM-dd வடிவில் உள்ளிடவும்.",
        ["Input cannot be empty."] = "இந்த விவரத்தை காலியாக விட முடியாது.",
        ["Select valid plot and crop IDs, and ensure the expected harvest is after the start date."] = "சரியான நிலம் மற்றும் பயிர் எண்களைத் தேர்ந்தெடுத்து, அறுவடை தேதி தொடக்கத் தேதிக்குப் பிறகு இருப்பதை உறுதிசெய்யவும்.",
        ["This plot already has a crop cycle that overlaps those dates."] = "இந்த நிலத்தில் அந்தத் தேதிகளுடன் மோதும் பயிர் சுழற்சி ஏற்கனவே உள்ளது.",
        ["Input quantity must be positive and cost cannot be negative."] = "இடுபொருள் அளவு பூஜ்யத்தைவிட அதிகமாகவும் செலவு எதிர்மறையல்லாததாகவும் இருக்க வேண்டும்.",
        ["Inputs can only be logged for a crop cycle in the Sown stage."] = "விதைக்கப்பட்ட நிலையில் உள்ள பயிர் சுழற்சிக்கே இடுபொருள் பயன்பாட்டைப் பதிவு செய்யலாம்.",
        ["Input usage date must fall within the crop cycle."] = "இடுபொருள் பயன்படுத்திய தேதி பயிர் சுழற்சிக்குள் இருக்க வேண்டும்.",
        ["A restricted input cannot be used within 14 days before expected harvest."] = "எதிர்பார்க்கப்படும் அறுவடைக்கு முந்தைய 14 நாட்களுக்குள் கட்டுப்படுத்தப்பட்ட இடுபொருளைப் பயன்படுத்த முடியாது.",
        ["Only a sown crop cycle can be harvested."] = "விதைக்கப்பட்ட பயிர் சுழற்சியையே அறுவடை செய்யலாம்.",
        ["Harvest quantity must be greater than zero."] = "அறுவடை அளவு பூஜ்யத்தைவிட அதிகமாக இருக்க வேண்டும்.",
        ["Harvest date cannot be before the cycle start date."] = "அறுவடை தேதி சுழற்சி தொடங்கிய தேதிக்கு முந்தையதாக இருக்க முடியாது.",
        ["Produce can only be listed after harvest."] = "அறுவடைக்குப் பிறகே விளைபொருளைப் பட்டியலிடலாம்.",
        ["The total quantity listed cannot exceed the quantity harvested."] = "பட்டியலிட்ட மொத்த அளவு அறுவடை அளவைவிட அதிகமாக இருக்க முடியாது.",
        ["Sale quantity must be positive, price non-negative, and commission between 0 and 100 percent."] = "விற்பனை அளவு பூஜ்யத்தைவிட அதிகமாகவும் விலை எதிர்மறையல்லாததாகவும், கமிஷன் 0 முதல் 100 சதவீதத்திற்குள் இருக்கவும் வேண்டும்.",
        ["Sale quantity exceeds the lot's available quantity."] = "விற்பனை அளவு தொகுதியில் உள்ள இருப்பை விட அதிகம்.",
        ["Sale price cannot be below the lot's reserve price."] = "விற்பனை விலை தொகுதியின் குறைந்தபட்ச விலைக்குக் குறைவாக இருக்க முடியாது.",
        ["Crop cycle {0} was not found."] = "பயிர் சுழற்சி எண் {0} கிடைக்கவில்லை.",
        ["Only a planned crop cycle can be marked as sown."] = "திட்டமிடப்பட்ட பயிர் சுழற்சியையே விதைக்கப்பட்டதாகக் குறிக்க முடியும்.",
        ["Only a sown crop cycle can be recorded as harvested."] = "விதைக்கப்பட்ட பயிர் சுழற்சியையே அறுவடை செய்யப்பட்டதாகப் பதிவு செய்ய முடியும்."
    };

    public ConsoleLanguage Language { get; private set; } = ConsoleLanguage.English;

    public string Translate(string text)
    {
        return Language == ConsoleLanguage.Tamil && TamilTranslations.TryGetValue(text, out var translation)
            ? translation
            : text;
    }

    public string Format(string template, params object?[] values)
    {
        return string.Format(Translate(template), values);
    }

    public ConsoleLanguage ToggleLanguage()
    {
        Language = Language == ConsoleLanguage.English ? ConsoleLanguage.Tamil : ConsoleLanguage.English;
        return Language;
    }
}
