using System;
using System.Collections.Generic;
using UnityEngine;

namespace GestureEngine
{
    [Serializable]
    public class PartInfoEntry
    {
        public string objectName;

        public LocalizedText displayName;
        public LocalizedText description;
        public LocalizedText features;
        public LocalizedText use;

        public string category;

        public string GetDisplayName()
        {
            if (displayName == null)
                return objectName;

            return displayName.Get(
                LocalizationManager.Instance != null
                    ? LocalizationManager.Instance.CurrentLanguage
                    : GEngineLanguage.English);
        }

        public string GetDescription()
        {
            if (description == null)
                return "";

            return description.Get(
                LocalizationManager.Instance != null
                    ? LocalizationManager.Instance.CurrentLanguage
                    : GEngineLanguage.English);
        }

        public string GetFeatures()
        {
            if (features == null)
                return "";

            return features.Get(
                LocalizationManager.Instance != null
                    ? LocalizationManager.Instance.CurrentLanguage
                    : GEngineLanguage.English);
        }

        public string GetUse()
        {
            if (use == null)
                return "";

            return use.Get(
                LocalizationManager.Instance != null
                    ? LocalizationManager.Instance.CurrentLanguage
                    : GEngineLanguage.English);
        }
    }

    public class PartInfoDatabase : MonoBehaviour
    {
        public static PartInfoDatabase Instance { get; private set; }

        public List<PartInfoEntry> entries =
            new List<PartInfoEntry>();

        private Dictionary<string, PartInfoEntry> _lookup =
            new Dictionary<string, PartInfoEntry>(
                StringComparer.OrdinalIgnoreCase);

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;

            CreateDatabase();
            BuildLookup();

            Debug.Log(
                "PART DATABASE READY: " +
                _lookup.Count +
                " entries.");
        }

        private void BuildLookup()
        {
            _lookup.Clear();

            foreach (PartInfoEntry entry in entries)
            {
                if (entry == null)
                    continue;

                if (string.IsNullOrWhiteSpace(
                    entry.objectName))
                    continue;

                string key =
                    NormalizeObjectName(
                        entry.objectName);

                if (!_lookup.ContainsKey(key))
                {
                    _lookup.Add(key, entry);
                }
            }
        }

        public PartInfoEntry GetInfo(
            string rawObjectName)
        {
            if (string.IsNullOrWhiteSpace(
                rawObjectName))
            {
                return null;
            }

            string key =
                NormalizeObjectName(
                    rawObjectName);

            if (_lookup.TryGetValue(
                key,
                out PartInfoEntry entry))
            {
                return entry;
            }

            return null;
        }

        private string NormalizeObjectName(
            string raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
                return "";

            string value = raw.Trim();

            int first =
                value.IndexOf('_');

            if (first < 0)
                return value;

            int second =
                value.IndexOf(
                    '_',
                    first + 1);

            if (second > 0)
            {
                return value.Substring(
                    0,
                    second);
            }

            return value;
        }

        private void CreateDatabase()
        {
            entries.Clear();

            // -------------------------------------------------
            // VALVE SPRINGS
            // -------------------------------------------------

            AddPart(
                "Object_11",
                "Valve Spring 7",
                "Valve Spring");

            AddPart(
                "Object_41",
                "Valve Spring 6",
                "Valve Spring");

            AddPart(
                "Object_46",
                "Valve Spring 8",
                "Valve Spring");

            AddPart(
                "Object_111",
                "Valve Spring 2",
                "Valve Spring");

            AddPart(
                "Object_136",
                "Valve Spring 3",
                "Valve Spring");

            AddPart(
                "Object_186",
                "Valve Spring 1",
                "Valve Spring");

            AddPart(
                "Object_391",
                "Valve Spring 4",
                "Valve Spring");

            AddPart(
                "Object_426",
                "Valve Spring 5",
                "Valve Spring");

            // -------------------------------------------------
            // SPARK PLUGS
            // -------------------------------------------------

            AddPart(
                "Object_16",
                "Spark Plug 7",
                "Spark Plug");

            AddPart(
                "Object_56",
                "Spark Plug 8",
                "Spark Plug");

            AddPart(
                "Object_126",
                "Spark Plug 3",
                "Spark Plug");

            AddPart(
                "Object_141",
                "Spark Plug 4",
                "Spark Plug");

            AddPart(
                "Object_196",
                "Spark Plug 2",
                "Spark Plug");

            AddPart(
                "Object_206",
                "Spark Plug 1",
                "Spark Plug");

            AddPart(
                "Object_421",
                "Spark Plug 6",
                "Spark Plug");

            AddPart(
                "Object_466",
                "Spark Plug 5",
                "Spark Plug");

            // -------------------------------------------------
            // VALVE RETAINERS
            // -------------------------------------------------

            AddPart(
                "Object_21",
                "Valve Retainer 7",
                "Valve Retainer");

            AddPart(
                "Object_31",
                "Valve Retainer 8",
                "Valve Retainer");

            AddPart(
                "Object_106",
                "Valve Retainer 2",
                "Valve Retainer");

            AddPart(
                "Object_131",
                "Valve Retainer 3",
                "Valve Retainer");

            AddPart(
                "Object_151",
                "Valve Retainer 4",
                "Valve Retainer");

            AddPart(
                "Object_181",
                "Valve Retainer 1",
                "Valve Retainer");

            AddPart(
                "Object_416",
                "Valve Retainer 5",
                "Valve Retainer");

            AddPart(
                "Object_471",
                "Valve Retainer 6",
                "Valve Retainer");

            // -------------------------------------------------
            // ROCKER ARMS
            // -------------------------------------------------

            AddPart(
                "Object_26",
                "Rocker Arm 7",
                "Rocker Arm");

            AddPart(
                "Object_61",
                "Rocker Arm 8",
                "Rocker Arm");

            AddPart(
                "Object_101",
                "Rocker Arm 3",
                "Rocker Arm");

            AddPart(
                "Object_116",
                "Rocker Arm 2",
                "Rocker Arm");

            AddPart(
                "Object_166",
                "Rocker Arm 1",
                "Rocker Arm");

            AddPart(
                "Object_341",
                "Rocker Arm 4",
                "Rocker Arm");

            AddPart(
                "Object_436",
                "Rocker Arm 5",
                "Rocker Arm");

            AddPart(
                "Object_446",
                "Rocker Arm 6",
                "Rocker Arm");

            // -------------------------------------------------
            // PISTONS
            // -------------------------------------------------

            AddPart(
                "Object_66",
                "Piston 1",
                "Piston");

            AddPart(
                "Object_216",
                "Piston 2",
                "Piston");

            AddPart(
                "Object_231",
                "Piston 3",
                "Piston");

            AddPart(
                "Object_326",
                "Piston 4",
                "Piston");

            AddPart(
                "Object_221",
                "Piston 5",
                "Piston");

            AddPart(
                "Object_261",
                "Piston 6",
                "Piston");

            AddPart(
                "Object_316",
                "Piston 7",
                "Piston");

            AddPart(
                "Object_301",
                "Piston 8",
                "Piston");

            // -------------------------------------------------
            // CONNECTING RODS
            // -------------------------------------------------

            AddPart(
                "Object_76",
                "Connecting Rod 1",
                "Connecting Rod");

            AddPart(
                "Object_236",
                "Connecting Rod 2",
                "Connecting Rod");

            AddPart(
                "Object_246",
                "Connecting Rod 3",
                "Connecting Rod");

            AddPart(
                "Object_306",
                "Connecting Rod 4",
                "Connecting Rod");

            AddPart(
                "Object_71",
                "Connecting Rod 5",
                "Connecting Rod");

            AddPart(
                "Object_271",
                "Connecting Rod 6",
                "Connecting Rod");

            AddPart(
                "Object_286",
                "Connecting Rod 7",
                "Connecting Rod");

            AddPart(
                "Object_291",
                "Connecting Rod 8",
                "Connecting Rod");

            // -------------------------------------------------
            // CYLINDER LINERS
            // -------------------------------------------------

            AddPart(
                "Object_81",
                "Cylinder Liner 1",
                "Cylinder Liner");

            AddPart(
                "Object_266",
                "Cylinder Liner 2",
                "Cylinder Liner");

            AddPart(
                "Object_226",
                "Cylinder Liner 3",
                "Cylinder Liner");

            AddPart(
                "Object_321",
                "Cylinder Liner 4",
                "Cylinder Liner");

            AddPart(
                "Object_241",
                "Cylinder Liner 5",
                "Cylinder Liner");

            AddPart(
                "Object_251",
                "Cylinder Liner 6",
                "Cylinder Liner");

            AddPart(
                "Object_281",
                "Cylinder Liner 7",
                "Cylinder Liner");

            AddPart(
                "Object_296",
                "Cylinder Liner 8",
                "Cylinder Liner");

            // -------------------------------------------------
            // VALVES
            // -------------------------------------------------

            AddPart(
                "Object_171",
                "Valve 1",
                "Valve");

            AddPart(
                "Object_121",
                "Valve 2",
                "Valve");

            AddPart(
                "Object_96",
                "Valve 3",
                "Valve");

            AddPart(
                "Object_356",
                "Valve 4",
                "Valve");

            AddPart(
                "Object_441",
                "Valve 5",
                "Valve");

            AddPart(
                "Object_51",
                "Valve 6",
                "Valve");

            AddPart(
                "Object_476",
                "Valve 7",
                "Valve");

            AddPart(
                "Object_396",
                "Valve 8",
                "Valve");

            // -------------------------------------------------
            // MAIN ENGINE PARTS
            // -------------------------------------------------

            AddPart(
                "Object_86",
                "Crankshaft",
                "Crankshaft");

            AddPart(
                "Object_146",
                "Timing Chain A",
                "Timing Chain");

            AddPart(
                "Object_256",
                "Timing Chain B",
                "Timing Chain");

            AddPart(
                "Object_201",
                "Camshaft A",
                "Camshaft");

            AddPart(
                "Object_366",
                "Camshaft B",
                "Camshaft");

            AddPart(
                "Object_156",
                "Exhaust Manifold A",
                "Exhaust Manifold");

            AddPart(
                "Object_461",
                "Exhaust Manifold B",
                "Exhaust Manifold");

            AddPart(
                "Object_176",
                "Intake Manifold",
                "Intake Manifold");

            AddPart(
                "Object_211",
                "Cylinder Head A",
                "Cylinder Head");

            AddPart(
                "Object_431",
                "Cylinder Head B",
                "Cylinder Head");

            AddPart(
                "Object_361",
                "Valve Cover A",
                "Valve Cover");

            AddPart(
                "Object_371",
                "Valve Cover B",
                "Valve Cover");

            AddPart(
                "Object_336",
                "Valve Cover End A",
                "Valve Cover End");

            AddPart(
                "Object_386",
                "Valve Cover End B",
                "Valve Cover End");

            AddPart(
                "Object_381",
                "Engine Block",
                "Engine Block");

            AddPart(
                "Object_376",
                "Engine Block Gasket",
                "Engine Block Gasket");

            AddPart(
                "Object_346",
                "Cooling Fan",
                "Cooling Fan");

            AddPart(
                "Object_191",
                "Radiator",
                "Radiator");

            AddPart(
                "Object_161",
                "Oil Filter A",
                "Oil Filter");

            AddPart(
                "Object_451",
                "Oil Filter B",
                "Oil Filter");

            AddPart(
                "Object_36",
                "Air Filter Housing A",
                "Air Filter Housing");

            AddPart(
                "Object_411",
                "Air Filter Housing B",
                "Air Filter Housing");

            AddPart(
                "Object_91",
                "Front Pulley A",
                "Front Pulley");

            AddPart(
                "Object_311",
                "Front Pulley B",
                "Front Pulley");

            AddPart(
                "Object_401",
                "Front Pulley C",
                "Front Pulley");

            AddPart(
                "Object_276",
                "Timing Gear A",
                "Timing Gear");

            AddPart(
                "Object_331",
                "Timing Gear B",
                "Timing Gear");

            AddPart(
                "Object_406",
                "Timing Gear C",
                "Timing Gear");

            AddPart(
                "Object_351",
                "Exhaust Header A",
                "Exhaust Header");

            AddPart(
                "Object_456",
                "Exhaust Header B",
                "Exhaust Header");
        }

        private void AddPart(
            string objectName,
            string englishName,
            string category)
        {
            LocalizedText name =
                CreateName(
                    englishName,
                    category);

            LocalizedText description =
                CreateDescription(category);

            LocalizedText features =
                CreateFeatures(category);

            LocalizedText use =
                CreateUse(category);

            entries.Add(
                new PartInfoEntry
                {
                    objectName = objectName,
                    displayName = name,
                    description = description,
                    features = features,
                    use = use,
                    category = category
                });
        }

        private LocalizedText CreateName(
            string english,
            string category)
        {
            string suffix = "";

            int index =
                english.IndexOf(
                    category,
                    StringComparison.OrdinalIgnoreCase);

            if (index >= 0)
            {
                suffix =
                    english.Substring(
                        category.Length);
            }

            string tamilCategory =
                TranslateCategoryTamil(category);

            string hindiCategory =
                TranslateCategoryHindi(category);

            return new LocalizedText(
                english,
                tamilCategory + suffix,
                hindiCategory + suffix);
        }

        private string TranslateCategoryTamil(
            string category)
        {
            switch (category)
            {
                case "Valve Spring":
                    return "வால்வு ஸ்பிரிங்";

                case "Spark Plug":
                    return "ஸ்பார்க் பிளக்";

                case "Valve Retainer":
                    return "வால்வு ரிடெய்னர்";

                case "Rocker Arm":
                    return "ராக்கர் ஆர்ம்";

                case "Piston":
                    return "பிஸ்டன்";

                case "Connecting Rod":
                    return "கனெக்டிங் ராட்";

                case "Cylinder Liner":
                    return "சிலிண்டர் லைனர்";

                case "Valve":
                    return "வால்வு";

                case "Crankshaft":
                    return "கிராங்க்ஷாஃப்ட்";

                case "Timing Chain":
                    return "டைமிங் செயின்";

                case "Camshaft":
                    return "கேம்ஷாஃப்ட்";

                case "Exhaust Manifold":
                    return "எக்ஸாஸ்ட் மேனிஃபோல்ட்";

                case "Intake Manifold":
                    return "இன்டேக் மேனிஃபோல்ட்";

                case "Cylinder Head":
                    return "சிலிண்டர் ஹெட்";

                case "Valve Cover":
                    return "வால்வு கவர்";

                case "Valve Cover End":
                    return "வால்வு கவர் எண்ட்";

                case "Engine Block":
                    return "எஞ்சின் பிளாக்";

                case "Engine Block Gasket":
                    return "எஞ்சின் பிளாக் கேஸ்கெட்";

                case "Cooling Fan":
                    return "கூலிங் ஃபேன்";

                case "Radiator":
                    return "ரேடியேட்டர்";

                case "Oil Filter":
                    return "ஆயில் ஃபில்டர்";

                case "Air Filter Housing":
                    return "ஏர் ஃபில்டர் ஹவுசிங்";

                case "Front Pulley":
                    return "ஃப்ரண்ட் புல்லி";

                case "Timing Gear":
                    return "டைமிங் கியர்";

                case "Exhaust Header":
                    return "எக்ஸாஸ்ட் ஹெடர்";

                default:
                    return category;
            }
        }

        private string TranslateCategoryHindi(
            string category)
        {
            switch (category)
            {
                case "Valve Spring":
                    return "वाल्व स्प्रिंग";

                case "Spark Plug":
                    return "स्पार्क प्लग";

                case "Valve Retainer":
                    return "वाल्व रिटेनर";

                case "Rocker Arm":
                    return "रॉकर आर्म";

                case "Piston":
                    return "पिस्टन";

                case "Connecting Rod":
                    return "कनेक्टिंग रॉड";

                case "Cylinder Liner":
                    return "सिलेंडर लाइनर";

                case "Valve":
                    return "वाल्व";

                case "Crankshaft":
                    return "क्रैंकशाफ्ट";

                case "Timing Chain":
                    return "टाइमिंग चेन";

                case "Camshaft":
                    return "कैमशाफ्ट";

                case "Exhaust Manifold":
                    return "एग्जॉस्ट मैनिफोल्ड";

                case "Intake Manifold":
                    return "इनटेक मैनिफोल्ड";

                case "Cylinder Head":
                    return "सिलेंडर हेड";

                case "Valve Cover":
                    return "वाल्व कवर";

                case "Valve Cover End":
                    return "वाल्व कवर एंड";

                case "Engine Block":
                    return "इंजन ब्लॉक";

                case "Engine Block Gasket":
                    return "इंजन ब्लॉक गैस्केट";

                case "Cooling Fan":
                    return "कूलिंग फैन";

                case "Radiator":
                    return "रेडिएटर";

                case "Oil Filter":
                    return "ऑयल फ़िल्टर";

                case "Air Filter Housing":
                    return "एयर फ़िल्टर हाउसिंग";

                case "Front Pulley":
                    return "फ्रंट पुली";

                case "Timing Gear":
                    return "टाइमिंग गियर";

                case "Exhaust Header":
                    return "एग्जॉस्ट हेडर";

                default:
                    return category;
            }
        }

        private LocalizedText CreateDescription(
            string category)
        {
            switch (category)
            {
                case "Piston":
                    return new LocalizedText(
                        "Reciprocating component that moves inside the cylinder and converts combustion pressure into mechanical motion.",
                        "சிலிண்டருக்குள் நகர்ந்து எரிப்பு அழுத்தத்தை இயந்திர இயக்கமாக மாற்றும் பாகம்.",
                        "सिलेंडर के अंदर चलने वाला और दहन दबाव को यांत्रिक गति में बदलने वाला भाग।");

                case "Connecting Rod":
                    return new LocalizedText(
                        "Mechanical link between the piston and crankshaft.",
                        "பிஸ்டன் மற்றும் கிராங்க்ஷாஃப்டை இணைக்கும் இயந்திர இணைப்பு.",
                        "पिस्टन और क्रैंकशाफ्ट के बीच यांत्रिक कड़ी।");

                case "Valve":
                    return new LocalizedText(
                        "Component that controls the flow of gases into or out of the cylinder.",
                        "சிலிண்டருக்குள் அல்லது வெளியே வாயுக்களின் ஓட்டத்தை கட்டுப்படுத்தும் பாகம்.",
                        "सिलेंडर के अंदर या बाहर गैसों के प्रवाह को नियंत्रित करने वाला भाग।");

                case "Valve Spring":
                    return new LocalizedText(
                        "Spring that returns the valve to its closed position.",
                        "வால்வை மூடிய நிலைக்கு மீண்டும் கொண்டு வரும் ஸ்பிரிங்.",
                        "वाल्व को बंद स्थिति में वापस लाने वाला स्प्रिंग।");

                case "Spark Plug":
                    return new LocalizedText(
                        "Ignition component that produces a spark for combustion.",
                        "எரிப்பிற்குத் தேவையான தீப்பொறியை உருவாக்கும் இக்னிஷன் பாகம்.",
                        "दहन के लिए स्पार्क उत्पन्न करने वाला इग्निशन भाग।");

                case "Valve Retainer":
                    return new LocalizedText(
                        "Component that secures the valve spring to the valve assembly.",
                        "வால்வு ஸ்பிரிங்கை வால்வு அமைப்பில் பாதுகாப்பாக வைத்திருக்கும் பாகம்.",
                        "वाल्व स्प्रिंग को वाल्व असेंबली में सुरक्षित रखने वाला भाग।");

                case "Rocker Arm":
                    return new LocalizedText(
                        "Lever that transfers camshaft movement to the valve.",
                        "கேம்ஷாஃப்ட் இயக்கத்தை வால்வுக்கு மாற்றும் லீவர்.",
                        "कैमशाफ्ट की गति को वाल्व तक पहुंचाने वाला लीवर।");

                case "Cylinder Liner":
                    return new LocalizedText(
                        "Inner cylindrical surface in which the piston moves.",
                        "பிஸ்டன் நகரும் உள் உருளை மேற்பரப்பு.",
                        "वह आंतरिक बेलनाकार सतह जिसमें पिस्टन चलता है।");

                case "Crankshaft":
                    return new LocalizedText(
                        "Rotating shaft that converts piston motion into rotary motion.",
                        "பிஸ்டன் இயக்கத்தை சுழற்சி இயக்கமாக மாற்றும் சுழலும் தண்டு.",
                        "पिस्टन की गति को घूर्णी गति में बदलने वाला घूमने वाला शाफ्ट।");

                case "Timing Chain":
                    return new LocalizedText(
                        "Chain that synchronizes crankshaft and camshaft timing.",
                        "கிராங்க்ஷாஃப்ட் மற்றும் கேம்ஷாஃப்ட் நேரத்தை ஒத்திசைக்கும் செயின்.",
                        "क्रैंकशाफ्ट और कैमशाफ्ट के समय को सिंक्रोनाइज़ करने वाली चेन।");

                case "Camshaft":
                    return new LocalizedText(
                        "Rotating shaft that controls valve opening and closing.",
                        "வால்வு திறப்பு மற்றும் மூடுதலை கட்டுப்படுத்தும் சுழலும் தண்டு.",
                        "वाल्व के खुलने और बंद होने को नियंत्रित करने वाला घूमने वाला शाफ्ट।");

                case "Engine Block":
                    return new LocalizedText(
                        "Main structural body of the engine.",
                        "எஞ்சினின் முக்கிய கட்டமைப்பு உடல்.",
                        "इंजन का मुख्य संरचनात्मक भाग।");

                case "Cylinder Head":
                    return new LocalizedText(
                        "Upper engine structure containing valves and combustion-chamber components.",
                        "வால்வுகள் மற்றும் எரிப்பு அறை கூறுகளைக் கொண்ட எஞ்சினின் மேல் பகுதி.",
                        "वाल्व और दहन कक्ष के घटकों को रखने वाला इंजन का ऊपरी भाग।");

                case "Intake Manifold":
                    return new LocalizedText(
                        "Distributes incoming air to the engine cylinders.",
                        "உள்வரும் காற்றை எஞ்சின் சிலிண்டர்களுக்கு பகிர்ந்தளிக்கிறது.",
                        "आने वाली हवा को इंजन के सिलेंडरों में वितरित करता है।");

                case "Exhaust Manifold":
                    return new LocalizedText(
                        "Collects exhaust gases from the engine cylinders.",
                        "எஞ்சின் சிலிண்டர்களிலிருந்து வெளியேறும் வாயுக்களை சேகரிக்கிறது.",
                        "इंजन सिलेंडरों से निकलने वाली गैसों को एकत्र करता है।");

                case "Radiator":
                    return new LocalizedText(
                        "Heat exchanger that removes heat from engine coolant.",
                        "எஞ்சின் கூலண்டிலிருந்து வெப்பத்தை அகற்றும் வெப்ப பரிமாற்றி.",
                        "इंजन कूलेंट से गर्मी हटाने वाला हीट एक्सचेंजर।");

                case "Cooling Fan":
                    return new LocalizedText(
                        "Fan that moves air to help cool the engine.",
                        "எஞ்சினை குளிர்விக்க காற்றை நகர்த்தும் விசிறி.",
                        "इंजन को ठंडा करने के लिए हवा प्रवाहित करने वाला पंखा।");

                case "Oil Filter":
                    return new LocalizedText(
                        "Filter that removes contaminants from engine oil.",
                        "எஞ்சின் ஆயிலிலிருந்து மாசுகளை அகற்றும் வடிகட்டி.",
                        "इंजन ऑयल से अशुद्धियाँ हटाने वाला फ़िल्टर।");

                case "Air Filter Housing":
                    return new LocalizedText(
                        "Housing that supports and protects the engine air filter.",
                        "எஞ்சின் ஏர் ஃபில்டரை தாங்கி பாதுகாக்கும் ஹவுசிங்.",
                        "इंजन एयर फ़िल्टर को रखने और सुरक्षित करने वाला हाउसिंग।");

                case "Front Pulley":
                    return new LocalizedText(
                        "Rotating pulley mounted at the front of the engine.",
                        "எஞ்சினின் முன்புறத்தில் பொருத்தப்பட்ட சுழலும் புல்லி.",
                        "इंजन के सामने लगा हुआ घूमने वाला पुली।");

                case "Timing Gear":
                    return new LocalizedText(
                        "Gear used to transfer motion in the engine timing system.",
                        "எஞ்சின் டைமிங் அமைப்பில் இயக்கத்தை மாற்றும் கியர்.",
                        "इंजन टाइमिंग सिस्टम में गति स्थानांतरित करने वाला गियर।");

                case "Exhaust Header":
                    return new LocalizedText(
                        "Exhaust passage that carries gases away from the engine.",
                        "எஞ்சினிலிருந்து வெளியேறும் வாயுக்களை எடுத்துச் செல்லும் எக்ஸாஸ்ட் பாதை.",
                        "इंजन से निकली गैसों को बाहर ले जाने वाला एग्जॉस्ट मार्ग।");

                case "Valve Cover":
                case "Valve Cover End":
                    return new LocalizedText(
                        "Protective cover for the valve-train assembly.",
                        "வால்வு டிரெயின் அமைப்பை பாதுகாக்கும் கவர்.",
                        "वाल्व ट्रेन असेंबली की सुरक्षा करने वाला कवर।");

                case "Engine Block Gasket":
                    return new LocalizedText(
                        "Sealing component used between engine block surfaces.",
                        "எஞ்சின் பிளாக் மேற்பரப்புகளுக்கு இடையில் பயன்படுத்தப்படும் சீலிங் பாகம்.",
                        "इंजन ब्लॉक की सतहों के बीच लगाया जाने वाला सीलिंग भाग।");

                default:
                    return new LocalizedText(
                        "Engine component used in the V8 engine assembly.",
                        "V8 எஞ்சின் அமைப்பில் பயன்படுத்தப்படும் எஞ்சின் பாகம்.",
                        "V8 इंजन असेंबली में उपयोग किया जाने वाला इंजन भाग।");
            }
        }

        private LocalizedText CreateFeatures(
            string category)
        {
            switch (category)
            {
                case "Piston":
                    return new LocalizedText(
                        "High-temperature, high-pressure operation.",
                        "அதிக வெப்பநிலை மற்றும் அதிக அழுத்த செயல்பாடு.",
                        "उच्च तापमान और उच्च दबाव संचालन।");

                case "Connecting Rod":
                    return new LocalizedText(
                        "Strong articulated mechanical connection.",
                        "வலுவான இயந்திர இணைப்பு.",
                        "मजबूत यांत्रिक कड़ी।");

                case "Valve":
                    return new LocalizedText(
                        "Precision sealing surface.",
                        "துல்லியமான சீலிங் மேற்பரப்பு.",
                        "सटीक सीलिंग सतह।");

                case "Valve Spring":
                    return new LocalizedText(
                        "Elastic restoring force.",
                        "மீளமைக்கும் நெகிழ்வுத் திறன்.",
                        "लोचदार पुनर्स्थापन बल।");

                case "Spark Plug":
                    return new LocalizedText(
                        "Heat-resistant electrode and high-voltage ignition.",
                        "வெப்பத்தைத் தாங்கும் எலக்ட்ரோடு மற்றும் உயர் மின்னழுத்த இக்னிஷன்.",
                        "गर्मी प्रतिरोधी इलेक्ट्रोड और उच्च वोल्टेज इग्निशन।");

                case "Crankshaft":
                    return new LocalizedText(
                        "Balanced rotating structure with multiple crank journals.",
                        "பல கிராங்க் ஜர்னல்களுடன் சமநிலைப்படுத்தப்பட்ட சுழலும் அமைப்பு.",
                        "कई क्रैंक जर्नल वाला संतुलित घूमने वाला ढांचा।");

                case "Camshaft":
                    return new LocalizedText(
                        "Precision cam profiles.",
                        "துல்லியமான கேம் வடிவங்கள்.",
                        "सटीक कैम प्रोफाइल।");

                default:
                    return new LocalizedText(
                        "Durable mechanical construction.",
                        "நீடித்த இயந்திர கட்டமைப்பு.",
                        "टिकाऊ यांत्रिक संरचना।");
            }
        }

        private LocalizedText CreateUse(
            string category)
        {
            switch (category)
            {
                case "Piston":
                    return new LocalizedText(
                        "Transfers combustion force to the connecting rod.",
                        "எரிப்பு விசையை கனெக்டிங் ராடுக்கு மாற்றுகிறது.",
                        "दहन बल को कनेक्टिंग रॉड तक पहुंचाता है।");

                case "Connecting Rod":
                    return new LocalizedText(
                        "Transfers piston force to the crankshaft.",
                        "பிஸ்டன் விசையை கிராங்க்ஷாஃப்டுக்கு மாற்றுகிறது.",
                        "पिस्टन बल को क्रैंकशाफ्ट तक पहुंचाता है।");

                case "Valve":
                    return new LocalizedText(
                        "Controls intake or exhaust gas flow.",
                        "இன்டேக் அல்லது எக்ஸாஸ்ட் வாயு ஓட்டத்தை கட்டுப்படுத்துகிறது.",
                        "इनटेक या एग्जॉस्ट गैस प्रवाह को नियंत्रित करता है।");

                case "Valve Spring":
                    return new LocalizedText(
                        "Returns the valve to its closed position.",
                        "வால்வை மூடிய நிலைக்கு மீண்டும் கொண்டு வருகிறது.",
                        "वाल्व को बंद स्थिति में वापस लाता है।");

                case "Spark Plug":
                    return new LocalizedText(
                        "Ignites the air-fuel mixture.",
                        "காற்று-எரிபொருள் கலவையை பற்றவைக்கிறது.",
                        "वायु-ईंधन मिश्रण को प्रज्वलित करता है।");

                case "Crankshaft":
                    return new LocalizedText(
                        "Converts reciprocating piston motion into rotary motion.",
                        "பிஸ்டனின் முன்னும் பின்னுமான இயக்கத்தை சுழற்சி இயக்கமாக மாற்றுகிறது.",
                        "पिस्टन की आवागामी गति को घूर्णी गति में बदलता है।");

                case "Camshaft":
                    return new LocalizedText(
                        "Controls valve timing.",
                        "வால்வு நேரத்தை கட்டுப்படுத்துகிறது.",
                        "वाल्व टाइमिंग को नियंत्रित करता है।");

                case "Radiator":
                    return new LocalizedText(
                        "Cools the engine coolant.",
                        "எஞ்சின் கூலண்டை குளிர்விக்கிறது.",
                        "इंजन कूलेंट को ठंडा करता है।");

                case "Cooling Fan":
                    return new LocalizedText(
                        "Helps reduce engine temperature.",
                        "எஞ்சின் வெப்பநிலையை குறைக்க உதவுகிறது.",
                        "इंजन का तापमान कम करने में सहायता करता है।");

                case "Oil Filter":
                    return new LocalizedText(
                        "Keeps lubricating oil clean.",
                        "லூப்ரிகேஷன் ஆயிலை சுத்தமாக வைத்திருக்கிறது.",
                        "लुब्रिकेशन ऑयल को साफ रखता है।");

                default:
                    return new LocalizedText(
                        "Supports the operation of the V8 engine.",
                        "V8 எஞ்சின் செயல்பாட்டிற்கு ஆதரவு அளிக்கிறது.",
                        "V8 इंजन के संचालन में सहायता करता है।");
            }
        }
    }
}