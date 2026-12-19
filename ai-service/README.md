# Kitsune AI Service

Python FastAPI microservice responsible for future AI capabilities (JLPT question synthesis, personalized Kanji mnemonics, adaptive SRS tutoring).

## Local Run

```powershell
python -m venv .venv
.\.venv\Scripts\Activate.ps1
pip install -r requirements.txt
uvicorn app.main:app --reload --port 8000
```
