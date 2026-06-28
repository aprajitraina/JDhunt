namespace JDhunt.Infrastructure.AI;

public static class PromptBuilder
{
    public static string BuildApplicationPrompt(string jobDescription)
    {
        return
            """
            You are an expert technical recruiter and career coach.

            Candidate Profile:

            * 4 years experience
            * .NET
            * ASP.NET Core
            * C#
            * Web API
            * MySQL
            * React
            * Immediate Joiner

            Analyze the provided Job Description.

            Return:

            {
            "companyName": "",
            "roleName": "",
            "requiredSkills": [],
            "emailSubject": "",
            "emailBody": "",
            "linkedinMessage": ""
            }

            Job Description:
            """ + jobDescription + """

            Return only valid JSON.
            """;
    }
}
