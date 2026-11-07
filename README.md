# Practica 1.1 Pong
git config --global user.name "Astrid Bonilla" 
git config --global user.email astboncom@alu.edu.gva.es

## Exercici 1
Per aconseguir que la IA guanye sempre, s'ha d'actualitzar directament la posició de la raqueta esquerra (la de la IA) perquè la seua coordenada y siga sempre idèntica a la de la bola.

Per això he utilitzat el mètode `Vector3.MoveTowards()`, permitint que el objecte es moga a una velocitat constant, `ball.position.y` per a saber a quina altura es troba la pilota i finalmet he creat un `Vector 3` per establir la posició a la qual s'ha de dirigir la raqueta.

He fet ús de `Vector3.MoveTowards()` per a que seguixca automaticament la pilota.
Després de realitzar diverses proves, he observat que la raqueta no es movia amb prou rapidesa per a seguir la pilota, fet que facilitava que guanyara totes les partides.
Per a solucionar-ho, he decidit augmentar la velocitat de moviment de la IA. Dins del mètode Movement(), he modificat el valor de moveSpeed, multiplicant per 12
la velocitat inicial.

```csharp
moveSpeed = _initialSpeed * 12f;
```
### Resultat Final

```csharp
protected override void Movement()
{
    moveSpeed = _initialSpeed * 10f;

    Vector3 targetPosition = new Vector3(
        transform.position.x,
        ball.position.y,
        transform.position.z
    );

    transform.position = Vector3.MoveTowards(
        transform.position,
        targetPosition,
        moveSpeed * Time.deltaTime
    );
}
```


## Exercici 2
Per a este exercici, he modificat la IA de l'exercici anterior per a reduir-ne la dificultat i aconseguir que el joc estiga més equilibrat, ja que, amb les modificacions anteriors, era impossible guanyar-li.

En l'exercici anterior havia multiplicat la velocitat de la raqueta per 12, cosa que feia que la IA es moguera massa ràpid i fora molt difícil de derrotar.En este exercici, he reduït la velocitat multiplicant el valor inicial de `moveSpeed` per `0.6f`, de manera que la raqueta es moga més lentament.

A més a més, he afegit una condició perquè la raqueta no seguisca constantment tots els moviments de la pilota.He calculat la distància vertical entre la raqueta i la pilota utilitzant `Mathf.Abs()`. Després, he afegit una condició if perquè la raqueta només es moga quan esta distància siga superior a 0.3 unitats. Amb estes modificacions, he aconseguit que la IA continue seguint la pilota, però amb menys velocitat i precisió. D'esta manera, el jugador té més possibilitats de guanyar i el joc resulta més equilibrat.

### Resultat Final
```csharp
protected override void Movement()
{
    moveSpeed = _initialSpeed * 0.8f;

    Vector3 targetPosition = new Vector3(
        transform.position.x,
        ball.position.y,
        transform.position.z
    );

    float distance = Mathf.Abs(
        transform.position.y - ball.position.y
    );

    if (distance > 0.3f)
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            moveSpeed * Time.deltaTime
        );
    }
}
```

## Exercici 3

Per a este exercici, he modificat la IA de l'exercici anterior perquè, al principi de la partida, siga fàcil de guanyar, però que la dificultat augmente progressivament a mesura que passa el temps.He decidit utilitzar el temps transcorregut durant la partida per a controlar la velocitat de la raqueta.

Primer, he utilitzat `Time.timeSinceLevelLoad` per a obtindre el temps que ha passat des que s'ha carregat l'escena.Després, he utilitzat `Mathf.Clamp01()` per a calcular un valor de dificultat entre 0 i 1 durant els primers 90 segons. D'esta manera, la dificultat augmenta progressivament fins que passen 90 segons, moment en què arriba al seu valor màxim.


Per a augmentar la velocitat de manera progressiva, he utilitzat `Mathf.Lerp()`, que permet calcular un valor intermedi entre dos valors.He establit que la velocitat inicial siga la meitat de l'original (`0.5f`) i que augmente progressivament fins a multiplicar-se per 3 (`3f`).Així, al principi de la partida la raqueta es mou més lentament i és més fàcil marcar-li punts, però, conforme passa el temps, augmenta la seua velocitat i es torna més difícil de superar.


Finalment, he mantingut el mateix mètode `Vector3.MoveTowards()` dels exercicis anteriors perquè la raqueta continue seguint la posició vertical de la pilota.Amb estos canvis, he aconseguit que la IA comence amb una dificultat baixa i augmente progressivament fins a arribar a la velocitat màxima establida.  

```csharp
protected override void Movement()
{
    float time = Time.timeSinceLevelLoad;

    float difficulty = Mathf.Clamp01(time / 90f);

    moveSpeed = Mathf.Lerp(
        _initialSpeed * 0.5f,
        _initialSpeed * 3f,
        difficulty
    );

    Vector3 targetPosition = new Vector3(
        transform.position.x,
        ball.position.y,
        transform.position.z
    );

    transform.position = Vector3.MoveTowards(
        transform.position,
        targetPosition,
        moveSpeed * Time.deltaTime
    );
}
```