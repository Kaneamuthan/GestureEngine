using UnityEngine;

namespace GestureEngine
{
    public class EngineInfo : MonoBehaviour
    {
        public static EngineInfo Instance { get; private set; }

        // =========================================================
        // ENGINE NAME
        // =========================================================

        [Header("Engine Name")]
        public LocalizedText engineName;

        // =========================================================
        // WORKING
        // =========================================================

        [Header("Working")]
        [TextArea(4, 8)]
        public LocalizedText working;

        // =========================================================
        // FUEL TYPE
        // =========================================================

        [Header("Fuel Type")]
        public LocalizedText fuelType;

        // =========================================================
        // DESCRIPTION
        // =========================================================

        [Header("Description")]
        [TextArea(4, 8)]
        public LocalizedText description;

        // =========================================================
        // APPLICATION
        // =========================================================

        [Header("Application")]
        [TextArea(4, 8)]
        public LocalizedText application;

        // =========================================================
        // AWAKE
        // =========================================================

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;

            // Make sure existing Unity objects that contain
            // empty serialized LocalizedText fields still receive
            // the correct engine information.
            EnsureDefaultInformation();
        }

        // =========================================================
        // DEFAULT INFORMATION
        // =========================================================

        private void EnsureDefaultInformation()
        {
            // -----------------------------------------------------
            // ENGINE NAME
            // -----------------------------------------------------

            if (engineName == null)
            {
                engineName = new LocalizedText(
                    "V8 Engine",
                    "V8 எஞ்சின்",
                    "V8 इंजन"
                );
            }
            else
            {
                if (string.IsNullOrWhiteSpace(engineName.english))
                    engineName.english = "V8 Engine";

                if (string.IsNullOrWhiteSpace(engineName.tamil))
                    engineName.tamil = "V8 எஞ்சின்";

                if (string.IsNullOrWhiteSpace(engineName.hindi))
                    engineName.hindi = "V8 इंजन";
            }

            // -----------------------------------------------------
            // WORKING
            // -----------------------------------------------------

            if (working == null)
            {
                working = new LocalizedText(
                    GetEnglishWorking(),
                    GetTamilWorking(),
                    GetHindiWorking()
                );
            }
            else
            {
                if (string.IsNullOrWhiteSpace(working.english))
                    working.english = GetEnglishWorking();

                if (string.IsNullOrWhiteSpace(working.tamil))
                    working.tamil = GetTamilWorking();

                if (string.IsNullOrWhiteSpace(working.hindi))
                    working.hindi = GetHindiWorking();
            }

            // -----------------------------------------------------
            // FUEL TYPE
            // -----------------------------------------------------

            if (fuelType == null)
            {
                fuelType = new LocalizedText(
                    "Petrol / Gasoline",
                    "பெட்ரோல் / எரிபொருள்",
                    "पेट्रोल / गैसोलीन"
                );
            }
            else
            {
                if (string.IsNullOrWhiteSpace(fuelType.english))
                    fuelType.english = "Petrol / Gasoline";

                if (string.IsNullOrWhiteSpace(fuelType.tamil))
                    fuelType.tamil = "பெட்ரோல் / எரிபொருள்";

                if (string.IsNullOrWhiteSpace(fuelType.hindi))
                    fuelType.hindi = "पेट्रोल / गैसोलीन";
            }

            // -----------------------------------------------------
            // DESCRIPTION
            // -----------------------------------------------------

            if (description == null)
            {
                description = new LocalizedText(
                    GetEnglishDescription(),
                    GetTamilDescription(),
                    GetHindiDescription()
                );
            }
            else
            {
                if (string.IsNullOrWhiteSpace(description.english))
                    description.english = GetEnglishDescription();

                if (string.IsNullOrWhiteSpace(description.tamil))
                    description.tamil = GetTamilDescription();

                if (string.IsNullOrWhiteSpace(description.hindi))
                    description.hindi = GetHindiDescription();
            }

            // -----------------------------------------------------
            // APPLICATION
            // -----------------------------------------------------

            if (application == null)
            {
                application = new LocalizedText(
                    GetEnglishApplication(),
                    GetTamilApplication(),
                    GetHindiApplication()
                );
            }
            else
            {
                if (string.IsNullOrWhiteSpace(application.english))
                    application.english = GetEnglishApplication();

                if (string.IsNullOrWhiteSpace(application.tamil))
                    application.tamil = GetTamilApplication();

                if (string.IsNullOrWhiteSpace(application.hindi))
                    application.hindi = GetHindiApplication();
            }
        }

        // =========================================================
        // WORKING TEXT
        // =========================================================

        private string GetEnglishWorking()
        {
            return
                "A V8 engine has eight cylinders arranged in two banks "
                + "of four cylinders. It is a four-stroke internal combustion "
                + "engine. The pistons move inside the cylinders and rotate "
                + "the crankshaft through the connecting rods. The crankshaft "
                + "transfers mechanical power to the vehicle drivetrain.";
        }

        private string GetTamilWorking()
        {
            return
                "V8 எஞ்சினில் இரண்டு வரிசைகளில் தலா நான்கு சிலிண்டர்கள் "
                + "என மொத்தம் எட்டு சிலிண்டர்கள் உள்ளன. இது நான்கு நிலை "
                + "உள் எரிப்பு இயந்திரமாகும். பிஸ்டன்கள் சிலிண்டர்களுக்குள் "
                + "நகர்ந்து, இணைப்பு கம்பிகள் மூலம் கிராங்க்ஷாஃப்ட்டை "
                + "சுழற்றுகின்றன. கிராங்க்ஷாஃப்ட் இயந்திர சக்தியை வாகனத்தின் "
                + "இயக்க அமைப்பிற்கு அனுப்புகிறது.";
        }

        private string GetHindiWorking()
        {
            return
                "V8 इंजन में आठ सिलेंडर होते हैं, जो दो पंक्तियों में "
                + "चार-चार सिलेंडर के रूप में व्यवस्थित होते हैं। यह चार-स्ट्रोक "
                + "आंतरिक दहन इंजन है। पिस्टन सिलेंडर के अंदर चलते हैं और "
                + "कनेक्टिंग रॉड के माध्यम से क्रैंकशाफ्ट को घुमाते हैं। "
                + "क्रैंकशाफ्ट यांत्रिक शक्ति को वाहन के ड्राइवट्रेन तक पहुँचाता है।";
        }

        // =========================================================
        // DESCRIPTION TEXT
        // =========================================================

        private string GetEnglishDescription()
        {
            return
                "A V8 engine is an internal combustion engine with eight "
                + "cylinders arranged in a V-shaped configuration. The design "
                + "provides high power, smooth operation and strong torque "
                + "output. V8 engines are commonly used in performance cars, "
                + "SUVs, trucks and other high-power vehicles.";
        }

        private string GetTamilDescription()
        {
            return
                "V8 எஞ்சின் என்பது V வடிவ அமைப்பில் எட்டு சிலிண்டர்களைக் "
                + "கொண்ட உள் எரிப்பு இயந்திரமாகும். இது அதிக சக்தி, மென்மையான "
                + "இயக்கம் மற்றும் அதிக டார்க் வழங்குகிறது. V8 எஞ்சின்கள் "
                + "செயல்திறன் கார்கள், SUVகள், டிரக்குகள் மற்றும் அதிக சக்தி "
                + "தேவைப்படும் வாகனங்களில் பயன்படுத்தப்படுகின்றன.";
        }

        private string GetHindiDescription()
        {
            return
                "V8 इंजन एक आंतरिक दहन इंजन है जिसमें V आकार में व्यवस्थित "
                + "आठ सिलेंडर होते हैं। यह अधिक शक्ति, सुचारू संचालन और उच्च "
                + "टॉर्क प्रदान करता है। V8 इंजन का उपयोग आमतौर पर परफॉर्मेंस "
                + "कारों, SUV, ट्रकों और अन्य उच्च शक्ति वाले वाहनों में किया जाता है।";
        }

        // =========================================================
        // APPLICATION TEXT
        // =========================================================

        private string GetEnglishApplication()
        {
            return
                "Automobiles, performance cars, SUVs, trucks, racing vehicles, "
                + "commercial vehicles and high-performance applications.";
        }

        private string GetTamilApplication()
        {
            return
                "கார்கள், செயல்திறன் வாகனங்கள், SUVகள், டிரக்குகள், "
                + "பந்தய வாகனங்கள், வர்த்தக வாகனங்கள் மற்றும் அதிக செயல்திறன் "
                + "பயன்பாடுகள்.";
        }

        private string GetHindiApplication()
        {
            return
                "ऑटोमोबाइल, परफॉर्मेंस कार, SUV, ट्रक, रेसिंग वाहन, "
                + "वाणिज्यिक वाहन और उच्च प्रदर्शन वाले अनुप्रयोग।";
        }

        // =========================================================
        // LOCALIZED GETTERS
        // =========================================================

        public string GetEngineName()
        {
            EnsureDefaultInformation();

            return GetLocalized(engineName);
        }

        public string GetWorking()
        {
            EnsureDefaultInformation();

            return GetLocalized(working);
        }

        public string GetFuelType()
        {
            EnsureDefaultInformation();

            return GetLocalized(fuelType);
        }

        public string GetDescription()
        {
            EnsureDefaultInformation();

            return GetLocalized(description);
        }

        public string GetApplication()
        {
            EnsureDefaultInformation();

            return GetLocalized(application);
        }

        // =========================================================
        // LOCALIZATION HELPER
        // =========================================================

        private string GetLocalized(LocalizedText text)
        {
            if (text == null)
                return "";

            if (LocalizationManager.Instance == null)
                return text.english;

            return text.Get(
                LocalizationManager.Instance.CurrentLanguage
            );
        }
    }
}