# Sukaldari Ihesa (Unity)

Unity bidez egindako 2D arcade joko sinplea. Proiektu hau **euskaraz** antolatuta dago: script-en izenak, aldagai nagusiak eta interfaze-testuak euskaraz jartzeko prestatuta.

## Jokoaren ideia
Jokalaria sukaldari bat da, eta ezker-eskuin mugituz goitik erortzen diren objektuak saihestu edo jaso behar ditu.

- **Puntuak ematen duten objektuak**: `kafea`, `hanburgesa`
- **Partida amaitzen duten objektuak**: `plater_haustua`, `olioa`

## Karpetaren edukia
- `Assets/Scripts/` → jokoaren script guztiak
- `Assets/Sprites/` → sprite sinpleak
- `Assets/Audio/` → soinu sinpleak
- `Unity_Muntaketa_Gida_EU.md` → Unityn nola muntatu azaldua

## Erabilitako script nagusiak
- `JokalariaMugitu.cs`
- `JokoKudeatzailea.cs`
- `ObjektuSortzailea.cs`
- `ObjektuaErori.cs`
- `ObjektuDatuak.cs`
- `TalkaKudeatzailea.cs`
- `MenuaKudeatu.cs`
- `BiratuEfektua.cs`

## Gomendatutako Unity bertsioa
Unity 2022 LTS edo berriagoa.

## Nola ireki
1. Unity Hub-en proiektu berri bat sortu: **2D Core**
2. ZIP honetako `Assets` karpetaren edukia proiektu berrira kopiatu
3. `Unity_Muntaketa_Gida_EU.md` fitxategiko urratsak jarraitu
4. Build Settings-en eszenak gehitu eta `Play` sakatu

## Oharra
Pakete honek **kodea, spriteak eta audioa** ematen ditu. Unity eszenak normalean editorean muntatzen dira; horregatik, gida oso zehatza sartuta dago eszena bakoitza minutu gutxitan prest uzteko.
