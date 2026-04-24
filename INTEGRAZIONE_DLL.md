# Integrazione `Genius_Monitor.dll`

Questa guida descrive come integrare la DLL del protocollo Genius in un altro progetto Windows.

## File da usare

Per integrare la DLL servono questi file generati:

- `BuildOutput/Debug/x64/Genius_Monitor.dll`
- `BuildOutput/Debug/x64/Genius_Monitor.lib`
- `Software/GeniusProtocolDll.h`

Se il progetto chiamante non linka direttamente la `.lib`, puoi anche caricare la DLL dinamicamente con `LoadLibrary` e `GetProcAddress`.

## API esportate

La DLL esporta queste funzioni:

- `GM_CreateSession`
- `GM_DestroySession`
- `GM_OpenSerial`
- `GM_CloseSerial`
- `GM_SetTimeout`
- `GM_ReadInstantValues`
- `GM_ReadStatus`
- `GM_ReadSerialNumbers`
- `GM_GetLastProtocolError`

## Tipi principali

### Handle sessione

```cpp
typedef void* GM_HANDLE;
```

Ogni sessione rappresenta un contesto protocollo separato.

### Valori istantanei

```cpp
typedef struct GM_InstantValues
{
    double p;
    double t;
    uint32_t Vm;
    uint32_t Vm_frac;
    uint32_t Vb;
    uint32_t Vb_frac;
    uint32_t Ve;
    uint32_t Ve_frac;
    double z;
    double c;
    uint16_t ch1;
    uint16_t ch2;
    uint16_t ch3;
    uint32_t diagnostic;
    double VTout;
} GM_InstantValues;
```

### Numeri seriali

```cpp
typedef struct GM_SerialNumbers
{
    char SN_Machine[16];
    char SN_Press[16];
    char SN_Pt100[16];
} GM_SerialNumbers;
```

## Parametri seriali

### Parita'

```cpp
#define GM_PARITY_NONE 0
#define GM_PARITY_ODD 1
#define GM_PARITY_EVEN 2
```

### Stop bit

```cpp
#define GM_STOPBITS_ONE 0
#define GM_STOPBITS_ONE_POINT_FIVE 1
#define GM_STOPBITS_TWO 2
```

## Sequenza minima di utilizzo

L'ordine corretto e':

1. `GM_CreateSession`
2. `GM_SetTimeout` opzionale
3. `GM_OpenSerial`
4. una o piu' chiamate protocollo
5. `GM_CloseSerial`
6. `GM_DestroySession`

## Significato dei parametri

### `GM_OpenSerial`

```cpp
int GM_OpenSerial(
    GM_HANDLE handle,
    uint8_t commChannel,
    uint8_t comPortNumber,
    uint32_t baudRate,
    uint16_t parity,
    uint16_t dataBits,
    uint16_t stopBits);
```

Note importanti:

- `commChannel`: indice canale interno libreria. Per uso normale usa `0`.
- `comPortNumber`: numero porta COM in forma naturale. Esempio: `1` per `COM1`, `7` per `COM7`.
- `baudRate`: valore Windows diretto, ad esempio `9600`, `19200`, `115200`.
- `dataBits`: in genere `8`.
- il valore di ritorno e' `TRUE/FALSE` come `int`.

### `GM_SetTimeout`

```cpp
void GM_SetTimeout(GM_HANDLE handle, int timeoutTicks100ms);
```

Il timeout e' espresso in tick da 100 ms:

- `10` = 1 secondo
- `20` = 2 secondi
- `50` = 5 secondi

## Esempio con link statico alla `.lib`

```cpp
#include "GeniusProtocolDll.h"
#include <iostream>

int main()
{
    GM_HANDLE h = GM_CreateSession();
    if (!h)
    {
        std::cerr << "Errore creazione sessione\n";
        return 1;
    }

    GM_SetTimeout(h, 20);

    if (!GM_OpenSerial(h, 0, 3, 9600, GM_PARITY_NONE, 8, GM_STOPBITS_ONE))
    {
        std::cerr << "Errore apertura seriale. Codice protocollo: "
                  << GM_GetLastProtocolError(h) << "\n";
        GM_DestroySession(h);
        return 1;
    }

    GM_InstantValues values = {};
    if (GM_ReadInstantValues(h, 0, 0, &values))
    {
        std::cout << "P = " << values.p << "\n";
        std::cout << "T = " << values.t << "\n";
        std::cout << "Z = " << values.z << "\n";
    }
    else
    {
        std::cerr << "Lettura fallita. Codice protocollo: "
                  << GM_GetLastProtocolError(h) << "\n";
    }

    uint8_t state = 0;
    if (GM_ReadStatus(h, &state))
    {
        std::cout << "State = " << static_cast<int>(state) << "\n";
    }

    GM_SerialNumbers serials = {};
    if (GM_ReadSerialNumbers(h, 0, &serials))
    {
        std::cout << "Machine SN = " << serials.SN_Machine << "\n";
    }

    GM_CloseSerial(h);
    GM_DestroySession(h);
    return 0;
}
```

## Esempio con caricamento dinamico

```cpp
#include <windows.h>
#include <iostream>
#include "GeniusProtocolDll.h"

int main()
{
    HMODULE dll = LoadLibraryA("Genius_Monitor.dll");
    if (!dll)
    {
        return 1;
    }

    auto GM_CreateSession_Fn = reinterpret_cast<GM_HANDLE (*)()>(
        GetProcAddress(dll, "GM_CreateSession"));
    auto GM_DestroySession_Fn = reinterpret_cast<void (*)(GM_HANDLE)>(
        GetProcAddress(dll, "GM_DestroySession"));
    auto GM_OpenSerial_Fn = reinterpret_cast<int (*)(GM_HANDLE, uint8_t, uint8_t, uint32_t, uint16_t, uint16_t, uint16_t)>(
        GetProcAddress(dll, "GM_OpenSerial"));

    if (!GM_CreateSession_Fn || !GM_DestroySession_Fn || !GM_OpenSerial_Fn)
    {
        FreeLibrary(dll);
        return 1;
    }

    GM_HANDLE h = GM_CreateSession_Fn();
    if (h)
    {
        GM_DestroySession_Fn(h);
    }

    FreeLibrary(dll);
    return 0;
}
```

## Error handling

La funzione:

```cpp
uint32_t GM_GetLastProtocolError(GM_HANDLE handle);
```

restituisce l'ultimo errore protocollo registrato nel buffer di ricezione.

Valori tipici gia' presenti nel progetto storico:

- `0`: nessun errore
- `1002`: timeout

Sono presenti anche altri codici interni del protocollo legacy.

## Note di integrazione

- La DLL e' Windows-only.
- La libreria usa MFC e Win32 serial API, quindi il progetto chiamante deve essere compilato su Windows.
- La temperatura letta da `GM_ReadInstantValues` arriva gia' convertita in gradi Celsius dal codice interno.
- Per il momento le API esportate coprono lettura istantanei, stato e numeri seriali. Le altre operazioni protocollo sono gia' nel core ma non ancora esposte nella facade C.

## Estensione futura consigliata

Se vuoi ampliare l'integrazione, i prossimi export utili da aggiungere sono:

- scrittura/lettura parametri gas
- lettura/scrittura calibrazioni
- preset contatori
- lettura anagrafica firmware
- gestione preconfigurazione modem

## Riepilogo rapido

Per partire subito:

1. copia `.dll`, `.lib` e `GeniusProtocolDll.h` nel progetto chiamante
2. usa `GM_CreateSession()`
3. apri la seriale con `GM_OpenSerial(..., 0, COMx, 9600, GM_PARITY_NONE, 8, GM_STOPBITS_ONE)`
4. esegui le letture
5. chiudi con `GM_CloseSerial()` e `GM_DestroySession()`
