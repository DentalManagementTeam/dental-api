using System.Text.RegularExpressions;

namespace DMS.Infrastructure.Notifications;

public static class MedicalPrivacyRedactor
{
    private static readonly HashSet<string> SensitiveKeywords = new(StringComparer.OrdinalIgnoreCase)
    {
        // Dental procedures & diagnoses
        "root canal", "endodontic", "extraction", "implant", "bone graft", "sinus lift",
        "abscess", "caries", "periodontitis", "gingivitis", "pulpitis", "malocclusion",
        "biopsy", "alveoloplasty", "frenectomy", "sedation", "nitrous oxide", "crown prep",
        "veneer", "denture", "scaling and root planing", "apicoectomy", "osteotomy",
        // Systemic medical conditions (PHI)
        "hiv", "aids", "hepatitis", "tuberculosis", "diabetes", "cancer", "chemotherapy",
        "radiation", "epilepsy", "bleeding disorder", "anticoagulant", "cardiac",
        "pacemaker", "heart attack", "angina", "asthma", "pregnancy", "hypertension",
        "syncope", "mronj", "bisphosphonate",
        // Medications
        "amoxicillin", "augmentin", "metronidazole", "flagyl", "erythromycin", "clindamycin",
        "ciprofloxacin", "tramadol", "codeine", "valium", "diazepam", "metformin",
        "ecosprin", "aspirin", "warfarin", "heparin", "prednisolone", "salbutamol", "ibuprofen 800mg"
    };

    private static readonly (Regex Pattern, string Replacement)[] RedactionRules =
    {
        (new Regex(@"\b(root canal( therapy)?|endodontic treatment)\b", RegexOptions.IgnoreCase), "dental treatment"),
        (new Regex(@"\b(tooth |teeth )?extractions?\b", RegexOptions.IgnoreCase), "dental procedure"),
        (new Regex(@"\b(dental )?implants?( surgery| placement)?\b", RegexOptions.IgnoreCase), "dental service"),
        (new Regex(@"\b(bone graft|sinus lift|alveoloplasty|frenectomy)\b", RegexOptions.IgnoreCase), "scheduled dental procedure"),
        (new Regex(@"\b(periodontal surgery|scaling and root planing)\b", RegexOptions.IgnoreCase), "hygiene & preventive care"),
        (new Regex(@"\b(abscess|caries|decay|cavity|periodontitis|gingivitis|pulpitis)\b", RegexOptions.IgnoreCase), "clinical care item"),
        (new Regex(@"\b(tooth #?\d{1,2}|teeth #?\d{1,2}(-\d{1,2})?)\b", RegexOptions.IgnoreCase), "dental visit"),
        (new Regex(@"\b(amoxicillin|augmentin|metronidazole|flagyl|clindamycin|tramadol|codeine|valium|diazepam)(\s+\d+\s*(mg|g|ml))?\b", RegexOptions.IgnoreCase), "prescribed dental medication"),
        (new Regex(@"\b(HIV|AIDS|Hepatitis [ABC]|Tuberculosis|Cancer|Chemotherapy|Epilepsy|MRONJ)\b", RegexOptions.IgnoreCase), "health profile record"),
        (new Regex(@"\bICD(-10)?\s*[A-Z]\d{2}(\.\d{1,2})?\b", RegexOptions.IgnoreCase), "clinical code")
    };

    public static bool ContainsSensitiveClinicalData(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return false;

        foreach (var keyword in SensitiveKeywords)
        {
            if (Regex.IsMatch(text, $@"\b{Regex.Escape(keyword)}\b", RegexOptions.IgnoreCase))
            {
                return true;
            }
        }

        // Check tooth numbers like #18, #36, etc.
        if (Regex.IsMatch(text, @"\btooth #?\d{1,2}\b", RegexOptions.IgnoreCase))
        {
            return true;
        }

        return false;
    }

    public static string SanitizeForExternalChannels(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return string.Empty;

        var sanitized = text;
        foreach (var (pattern, replacement) in RedactionRules)
        {
            sanitized = pattern.Replace(sanitized, replacement);
        }

        return sanitized;
    }

    public static string InterpolateTemplate(string template, Dictionary<string, string> parameters)
    {
        if (string.IsNullOrEmpty(template)) return string.Empty;

        var result = template;
        foreach (var kvp in parameters)
        {
            result = result.Replace($"{{{{{kvp.Key}}}}}", kvp.Value, StringComparison.OrdinalIgnoreCase);
        }

        return result;
    }
}
