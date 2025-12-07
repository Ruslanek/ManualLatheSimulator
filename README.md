# Manual Lathe Simulator v0.1

Prosty symulator tokarki obsługiwanej ręcznie, stworzony w Unity (2D, Built-in Render Pipeline).

Celem projektu jest wizualizacja podstawowej pracy tokarki: obrabianego materiału, wrzeciona, noża oraz ruchów posuwowych.

---

## ⚙ Funkcjonalności v0.1

- Widok 2D z boku:
  - wrzeciono (Chuck)
  - przedmiot obrabiany (Workpiece)
  - nóż tokarski (Tool)
- Sterowanie nożem z klawiatury:
  - ← → — posuw wzdłużny (oś Z)
  - ↑ ↓ — posuw poprzeczny (oś X)
- Obrót wrzeciona z zadanymi obrotami (SpindleController)
- Uproszczone zdejmowanie materiału:
  - przy kontakcie noża z materiałem jego grubość zmniejsza się na całej długości
  - jest to pierwsza, uproszczona wersja modelu (globalne zmniejszanie średnicy)

---

## 🧩 Technologie

- Unity 6 LTS (2D, Built-in Render Pipeline)
- C# (MonoBehaviour, Rigidbody2D, Collider2D, triggery)
- Podstawy fizyki 2D oraz sterowania klawiaturą

---

## 🚀 Jak uruchomić

1. Sklonuj repozytorium lub pobierz projekt jako ZIP.
2. Otwórz projekt za pomocą **Unity Hub**.
3. Wczytaj scenę:  
   `Assets/Scenes/MainScene.unity`
4. Kliknij **Play**.

Sterowanie:
- ← → — ruch wzdłuż osi tokarki  
- ↑ ↓ — ruch poprzeczny  
- Przy wejściu noża w materiał jego grubość zmniejsza się.

---

## 🔭 Plany rozwoju (v0.2+)

- Lokalna obróbka materiału (podział przedmiotu na segmenty wzdłuż osi X)
- Wyświetlanie aktualnych współrzędnych X/Z noża
- Panel UI do sterowania wrzecionem i posuwem
- Ograniczenia ruchów osi i ustalenie „punktu zero”
- Proste efekty wiórów i dźwięk skrawania
- Eksport profilu obrabianej części

---

## 📄 Licencja

Projekt został stworzony do celów edukacyjnych i demonstracyjnych.