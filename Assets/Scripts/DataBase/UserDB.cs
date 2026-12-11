using System;

[Serializable]
public class UserDB
{
    public string fullname;
    public string edad;
    public string genero;
    public string usuarioUTPL;
    public string provincia;

    public UserDB(string fullname, string edad, string genero, string usuarioUTPL, string provincia)
    {
        this.fullname = fullname;
        this.edad = edad;
        this.genero = genero;
        this.usuarioUTPL = usuarioUTPL;
        this.provincia = provincia;
    }
}

