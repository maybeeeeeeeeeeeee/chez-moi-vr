using System.Collections.Generic;

public enum Categorie { Famille, Enfance, Confort, Secret }

public enum Fin { Famille, Enfance, Confort, Tout, Secret }

public static class Fins
{
    public static string Titre(Fin fin)
    {
        if (fin == Fin.Famille) return "Fin Famille";
        if (fin == Fin.Enfance) return "Fin Enfance";
        if (fin == Fin.Confort) return "Fin Confort";
        if (fin == Fin.Tout) return "Fin Parfaite";
        return "Fin Secrète";
    }

    public static string Phrase(Fin fin)
    {
        if (fin == Fin.Famille) return "Pour toi la maison c'est la famille";
        if (fin == Fin.Enfance) return "Pour toi la maison c'est ton enfance";
        if (fin == Fin.Confort) return "Pour toi la maison c'est être bien chez soi";
        if (fin == Fin.Tout) return "Pour toi la maison c'est un peu de tout";
        return "La maison c'est toi";
    }

    public static Fin Calculer(List<Categorie> liste)
    {
        if (liste.Contains(Categorie.Secret)) return Fin.Secret;

        int f = 0, e = 0, c = 0;
        foreach (Categorie cat in liste)
        {
            if (cat == Categorie.Famille) f++;
            if (cat == Categorie.Enfance) e++;
            if (cat == Categorie.Confort) c++;
        }

        if (f >= 1 && e >= 1 && c >= 1) return Fin.Tout;
        if (f >= 2) return Fin.Famille;
        if (e >= 2) return Fin.Enfance;
        return Fin.Confort;
    }
}
