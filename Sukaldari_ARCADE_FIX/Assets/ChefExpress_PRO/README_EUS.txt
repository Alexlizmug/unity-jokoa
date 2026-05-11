# Chef Express PRO — Euskara

Pakete honetan asset berriak sartu dira `Assets/ChefExpress_PRO/` barruan.

## Zer dago barruan
- `Sprites/Backgrounds`: menu/joko atzeko planoak.
- `Sprites/UI`: logoa, botoiak, panelak, produktuen banderola eta txartelak.
- `Sprites/Icons`: hanburgesa, kafea, olio beltza, plater apurtua, sukaldaria, izarrak eta bihotza.
- `Scripts/ChefExpressProUI.cs`: 1920x1080 Canvas bat sortzeko UI PRO euskaraz.

## Unity-n egiteko
1. PNG guztiak hautatu eta ezarri: Texture Type = Sprite (2D and UI).
2. Collage edo asset zaharrak ez erabili; berriak `ChefExpress_PRO` karpetan daude.
3. Eszena batean Empty GameObject sortu: `ChefExpressPRO`.
4. Gehitu `ChefExpressProUI` script-a.
5. Inspectorrean esleitu spriteak izenen arabera.
6. Play sakatu.

Oharra: ezin izan dut Unity Editor bera exekutatu hemen, beraz eszena barruko Image/Button erreferentziak ezin dira automatikoki lotu. Hala ere, assetak, script-a eta egitura prest daude.
