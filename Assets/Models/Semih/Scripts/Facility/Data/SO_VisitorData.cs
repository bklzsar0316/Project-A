using UnityEngine;

/// <summary>
/// Yeni oyunun ziyaretci verisi. SO_PatientCaseData'dan turer; isim, konusma, ates ve nabiz alanlari
/// oradan gelir, bu sayede termometre ve nabiz tableti degismeden calisir.
/// Insan/anomali bilgisi de tabandaki patientIdentity alanidir (Human = insan, Monster = anomali).
/// </summary>
[CreateAssetMenu(fileName = "Visitor_", menuName = "Scriptable Objects/Facility/Visitor")]
public class SO_VisitorData : SO_PatientCaseData
{
    [Header("Talep")]
    [SerializeField] private VisitorRequestType requestType;
    [Tooltip("Yalnizca talep turu Product ise gerekir.")]
    [SerializeField] private SO_ProductData requestedProduct;
    [Tooltip("Monitordeki kayitta gorunen tek satirlik talep.")]
    [SerializeField] private string requestSummary;
    [Tooltip("Monitordeki kayit notu. Anlatilanla celisirse anomali ipucudur.")]
    [SerializeField, TextArea] private string registryNote;

    [Header("Ek replikler")]
    [Tooltip("Girisi dinledikten sonra tekrar konusulunca soyler.")]
    [SerializeField, TextArea] private string repeatLine;
    [Tooltip("Yalnizca urun isteyenler: urunu beklerken konusulunca soyler.")]
    [SerializeField, TextArea] private string waitingLine;
    [Tooltip("Yalnizca urun isteyenler: yanlis urun verilince soyler.")]
    [SerializeField, TextArea] private string wrongProductLine;

    [Header("Karar")]
    [SerializeField] private VisitorDecision correctDecision = VisitorDecision.Help;
    [SerializeField, Min(0)] private int reward = 10;
    [Tooltip("Yanlis kararda kaybedilen akil sagligi.")]
    [SerializeField, Min(0f)] private float sanityPenalty = 5f;
    [SerializeField, TextArea] private string helpResponse;
    [SerializeField, TextArea] private string rejectResponse;

    [Header("Gorunum")]
    [SerializeField] private Mesh bodyMesh;

    public VisitorRequestType RequestType => requestType;
    public SO_ProductData RequestedProduct => requestedProduct;
    public string RequestSummary => requestSummary;
    public string RegistryNote => registryNote;
    public string RepeatLine => repeatLine;
    public string WaitingLine => waitingLine;
    public string WrongProductLine => wrongProductLine;
    public VisitorDecision CorrectDecision => correctDecision;
    public int Reward => reward;
    public float SanityPenalty => sanityPenalty;
    public string HelpResponse => helpResponse;
    public string RejectResponse => rejectResponse;
    public Mesh BodyMesh => bodyMesh;
    public bool IsAnomaly => PatientIdentity == PatientIdentity.Monster;
}
