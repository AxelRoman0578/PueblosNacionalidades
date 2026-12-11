using System;
using UnityEngine;
using UnityEngine.UI;
using Vuforia;
using System.Collections.Generic;

// Vuforia removes its observer components during Deinit when switching cameras.
// Do not prevent that lifecycle; the callbacks below already handle a missing observer.
public class MyDefaultTrackableEventHandler : MonoBehaviour {
    public Text TextTargetName;  // Cambio de Transform a Text
    [SerializeField] private GameObject _Cont_Texto, _Cont_Anim;
    [SerializeField] private string _cadena;

    private ObserverBehaviour  mObserverBehaviour;

    public void EncontrarObjeto(){
        if (!mObserverBehaviour)
            mObserverBehaviour = GetComponent<ImageTargetBehaviour>();
        if (!mObserverBehaviour) return;
        _cadena = mObserverBehaviour.TargetName;
        UpdateText(_cadena);
        if (_Cont_Texto) _Cont_Texto.SetActive(true);
        if (_Cont_Anim) _Cont_Anim.SetActive(false);
    }

    public void PerderObjeto(){
        // Ignore the initial lost events from the other, untracked markers.
        if (string.IsNullOrEmpty(_cadena) || !TextTargetName) return;
        if (targetNameMappings.TryGetValue(_cadena, out string name) && TextTargetName.text != name) return;
        TextTargetName.text = "Identificando";
        if (_Cont_Texto) _Cont_Texto.SetActive(false);
        if (_Cont_Anim) _Cont_Anim.SetActive(true);
        _cadena = null;
    }

    private void Awake()
    {
        mObserverBehaviour = GetComponent<ImageTargetBehaviour>();
    }

    private Dictionary<string, string> targetNameMappings = new Dictionary<string, string>
    {
        { "AFRO", "AFROECUATORIANOS" },
        { "AWA", "AWÁ" },
        { "CHACHI", "CHACHI" },
        { "EPERA", "ÉPERA"},
        { "HUANCAVILCA", "HUANCAVILCA"},
        { "MANTA", "MANTA"},
        { "MONTUVIO", "MONTUBIO"},
        { "TSA_CHILA", "TSA'CHILA"},
        { "CHIBULEO", "CHIBULEO"},
        { "KANARI", "KAÑARI"},
        { "KARANKI", "KARANKI"},
        { "KAYAMBI", "KAYAMBI"},
        { "KISAPINCHA", "KISAPINCHA"},
        { "KITUKARA", "KITUKARA"},
        { "NATABUELA", "NATABUELA"},
        { "OTAVALO", "OTAVALO"},
        { "PANZALEO", "PANZALEO"},
        { "PASTOS", "PASTOS"},
        { "PURUHA", "PURUHÁ"},
        { "SALASACA", "SALASAKA"},
        { "SARAGURO", "SARAGURO"},
        { "TOMABELA", "TOMABELA"},
        { "WARANKA", "WARANKA"},
        { "ACHUAR", "ACHUAR"},
        { "ANDOA", "ANDOA"},
        { "AI_COFAN", "AI'COFAN"},
        { "KICHWA", "KICHWA"},
        { "SECOYA", "SECOYA"},
        { "SHIWIAR", "SHIWIAR"},
        { "SHUAR", "SHUAR"},
        { "SIONA", "SIONA"},
        { "WAORANI", "WAORANI"},
        { "ZAPARA", "ZÁPARA"},
    };

    private void UpdateText(string targetName)
    {
        if (TextTargetName && targetNameMappings.TryGetValue(targetName, out string newText))
        {
            TextTargetName.text = newText;
        }
        
    }

}
