# 🚀 Tankkipeli

**Unity 2D tank-taistelupeli retro-tyylillä**

## 📖 Kuvaus

Tankkipeli on 2D-toimintapeli, jossa pelaaja ohjaa tankkia ja taistelee vihollisia vastaan. Peli sisältää AI-ohjattuja vihollisia, tuhottavia esteitä ja dynaamisia partikkeliefektejä. Projekti on tehty Unity-pelimoottorilla C#-kielellä.

## 🎮 Ominaisuudet

- **Pelaajan ohjaus**: Tankki reagoi näppäimistöön ja/tai hiiren komentoihin
- **AI-viholliset**: Älykkäät vastustajat, jotka jahtaavat pelaajaa
- **Tuhottavat esteet**: Ympäristön elementtejä voi tuhota
- **Partikkeliefektit**: Räjähdykset ja muut visuaaliset tehosteet
- **Päävalikko**: Navigointi eri pelitilojen välillä
- **UI-järjestelmä**: Terveyspalkki, pisteet ja muut käyttöliittymäelementit
- **Ääniefektit**: Immersion lisäämiseksi

## 🛠️ Tekninen toteutus

### Käytetyt teknologiat
- **Unity Engine**: Pelimoottorina
- **C#**: Ohjelmointikielenä
- **2D Physics**: Fysiikkasimulointiin
- **Particle System**: Efekteihin

### Tärkeimmät skriptit
- `PlayerControls.cs` - Pelaajan tankkin ohjaus
- `AIControls.cs` - Tekoälyn käyttäytyminen
- `GameController.cs` - Pelin yleinen hallinta
- `Health.cs` - Terveysjärjestelmä
- `Projectile.cs` - Ammuksien toiminta
- `UIController.cs` - Käyttöliittymän hallinta
- `Spawner.cs` - Objektien generointi
- `SpawnBlocks.cs` - Esteiden luominen

## 🚀 Asentaminen ja käynnistäminen

### Vaatimukset
- Unity Editor (suositeltu versio: 2021.3 LTS tai uudempi)
- Windows/Mac/Linux
- Git

### Asennusohjeet

1. **Kloonaa repositorio**
   ```bash
   git clone [repository-url]
   cd "Tank Game First Iteration"
   ```

2. **Avaa Unity Editorissa**
   - Käynnistä Unity Hub
   - Klikkaa "Open" ja valitse projektin kansio
   - Odota, että Unity lataa projektin

3. **Käynnistä peli**
   - Avaa `Assets/Scenes/Main Menu.unity`
   - Paina Play-nappia Unity Editorissa

## 🎯 Peliohjeet

### Ohjaukset
- **Liikkuminen**: WASD tai nuolinäppäimet
- **Ampuminen**: Hiiren vasen painike tai välilyönti
- **Tähtääminen**: Hiiren liike

### Pelimekaniikka
- Tuhoa kaikki viholliset selvitäksesi tasosta
- Vältä vihollisten ammuksia
- Käytä esteitä suojana
- Kerää pisteitä tuhotuista vihollisista

## 🏗️ Projektin rakenne

```
Assets/
├── Materials/          # 3D-materiaalit
├── Prefabs/           # Uudelleenkäytettävät pelobjektit
├── Scenes/            # Pelinäkymät
├── Scripts/           # C#-skriptit
├── Sounds/            # Äänitiedostot
└── Textures/          # Kuvat ja spritet

ProjectSettings/       # Unity-projektin asetukset
Packages/             # Unity Package Manager riippuvuudet
```

## 🔧 Kehitys

### Uusien ominaisuuksien lisääminen
1. Luo uusi skripti `Assets/Scripts/` kansioon
2. Liitä skripti sopivaan GameObjectiin
3. Testaa toimivuus Unity Editorissa

### Uusien tasojen luominen
1. Duplikoi olemassa oleva scene
2. Muokkaa tasoa Scene viewissä
3. Päivitä Build Settings

## 🐛 Tiedossa olevat ongelmat

- [ ] AI saattaa joskus juuttua esteisiin
- [ ] Partikkeliefektit voivat aiheuttaa pientä hidastumista

## 📝 Muutosloki

### Versio 1.0 (Ensimmäinen iteraatio)
- Peruspelimekaniikka
- AI-viholliset
- Tuhottavat esteet
- Partikkeliefektit
- Päävalikko

## 🤝 Kehittäjät

- **J.A** - Päädeveloper

## 📄 Lisenssi

Tämä projekti on henkilökohtainen harjoitustyö. Käyttö omalla vastuulla.

---

**Vinkki**: Jos kohtaat ongelmia, tarkista Unity Console mahdollisten virheilmoitusten varalta!