from api.routers.api import improvements
from fastapi.testclient import TestClient
from mistralai.agents import Completed, Running

from conftest import build_app


def test_improvements_returns_completed_agent_text(monkeypatch) -> None:
    async def fake_run(message: str):
        return Completed(session_id="session", turn_id="turn", cursor="cursor", text="Plano do Doctor", output=None)

    monkeypatch.setattr(improvements, "run_agent", fake_run)
    client = TestClient(build_app())
    response = client.post("/api/improvements", json={"message": "Melhora o Doctor"})
    assert response.status_code == 200
    assert response.json()["status"] == "completed"
    assert response.json()["text"] == "Plano do Doctor"
    assert response.json()["session_id"] == "session"


def test_improvements_returns_running_agent_text(monkeypatch) -> None:
    async def fake_run(message: str):
        return Running(session_id="session", turn_id="turn", cursor="cursor", text="A trabalhar")

    monkeypatch.setattr(improvements, "run_agent", fake_run)
    client = TestClient(build_app())
    response = client.post("/api/improvements", json={"message": "Melhora o Guardian"})
    assert response.status_code == 200
    assert response.json()["status"] == "running"
    assert response.json()["text"] == "A trabalhar"
