using Azure;
using Azure.AI.TextAnalytics;

string subscriptionKey = "";
string endpointUri = "";

AzureKeyCredential azureKeyCredentials = new AzureKeyCredential(subscriptionKey);
var endpoint = new Uri(endpointUri);

TextAnalyticsClient client = new TextAnalyticsClient(endpoint, azureKeyCredentials);

string inputSearch = "Microsoft Azure, or just Azure (/ˈæʒər, ˈeɪʒər/ AZH-ər, AY-zhər, UK also /ˈæzjʊər, " +
    "ˈeɪzjʊər/ AZ-ure, AY-zure),[5][6][7] is the cloud computing platform developed by Microsoft. " +
    "It offers management, access and development of applications and services to individuals, companies, " +
    "and governments through its global infrastructure. " +
    "It also provides capabilities that are usually not included within other cloud platforms, " +
    "including software as a service (SaaS), platform as a service (PaaS), and infrastructure as a service (IaaS). " +
    "Microsoft Azure supports many programming languages, tools, and frameworks, " +
    "including Microsoft-specific and third-party software and systems.";

ExtractKeyPhrases(client, inputSearch);
ExtractEntities(client, inputSearch);
SentimentAnalysis(client);
RecognizePiiEntities(client);

void ExtractKeyPhrases(TextAnalyticsClient client, string inputSearch)
{
    KeyPhraseCollection phrases = client.ExtractKeyPhrases(inputSearch);
    if (phrases != null && phrases.Count > 0)
    {
        Console.WriteLine("\nKey Phrases: ");
        foreach (var item in phrases)
        {
            Console.WriteLine($"\t{item}  ");
        }
    }
}

void ExtractEntities(TextAnalyticsClient client, string inputSearch)
{
    CategorizedEntityCollection entities = client.RecognizeEntities(inputSearch);
    if (entities != null && entities.Count > 0)
    {
        //Entities
        Console.WriteLine("\nEntities: ");
        foreach (var item in entities)
        {
            Console.WriteLine($"\t{item.Text} ({item.Category})");
        }
    }

    //Linked entities
    LinkedEntityCollection linkedEntities = client.RecognizeLinkedEntities(inputSearch);
    if (linkedEntities != null && linkedEntities.Count > 0)
    {
        Console.WriteLine("\nLinked Entities: ");
        foreach (var item in linkedEntities)
        {
            Console.WriteLine($"\t{item.Name} ({item.Url})");
        }
    }
}


void SentimentAnalysis(TextAnalyticsClient client)
{
    var statements = new List<string>();
    statements.Add("I had a wonderful day.");
    statements.Add("Work from home is less productive for me. I hardly get to finish what I had planned.");
    statements.Add("I had a great day except for the part where I lost my wallet.");

    Console.WriteLine("\nLanguage Detection and Sentiment Analysis: ");
    foreach (var statement in statements)
    {
        DetectedLanguage detectedLang = client.DetectLanguage(statement, countryHint: "US");
        Console.WriteLine($"Language: {detectedLang.Name}, ISO6391Name: {detectedLang.Iso6391Name}, Confidence: {detectedLang.ConfidenceScore}");

        DocumentSentiment response = client.AnalyzeSentiment(statement);
        if (response != null)
        {
            Console.WriteLine("Statement: ");
            Console.WriteLine($"{response.Sentences.Select(s => s.Text).Aggregate((i, j) => i + "\n" + j)}\nSentiment: {response.Sentiment}\nScore:\nPositive: {response.ConfidenceScores.Positive}" +
                $"\nNegative: {response.ConfidenceScores.Negative}\nNeutral: {response.ConfidenceScores.Neutral}");

        }
    }
}

void RecognizePiiEntities(TextAnalyticsClient client)
{
    Console.WriteLine("\nRecognize PII: ");
    var statement = "Patient's name is Mukesh. His age is 45 and phone number is 9800989988 He is diagnosed with throat cancer.";
    PiiEntityCollection piiEntities = client.RecognizePiiEntities(statement);
    foreach (var item in piiEntities)
    {
        Console.WriteLine($"Statement: {statement}");
        Console.WriteLine($"Item: {item.Text}, Category: {item.Category}, Confidence: {item.ConfidenceScore}");
    }
}