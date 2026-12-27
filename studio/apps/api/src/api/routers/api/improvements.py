from typing import Literal

from fastapi import APIRouter
from mistralai.agents import Blocked, Completed, Failed, Running
from pydantic import BaseModel, Field

router = APIRouter()


class ImprovementRequest(BaseModel):
    message: str = Field(min_length=1, max_length=4000)


class ImprovementResponse(BaseModel):
    status: Literal["completed", "failed", "running", "blocked"]
    text: str | None = None
    session_id: str | None = None
    turn_id: str | None = None


async def run_agent(message: str):
    from agent.main import agent

    return await agent.run(message)


@router.post("", operation_id="improve_mod", response_model=ImprovementResponse)
async def improve_mod(request: ImprovementRequest) -> ImprovementResponse:
    result = await run_agent(request.message)
    if isinstance(result, Completed):
        text = result.text or (result.output if isinstance(result.output, str) else None)
        return ImprovementResponse(status="completed", text=text, session_id=result.session_id, turn_id=result.turn_id)
    if isinstance(result, Failed):
        return ImprovementResponse(status="failed", text=str(result.error), session_id=result.session_id, turn_id=result.turn_id)
    if isinstance(result, Running):
        return ImprovementResponse(status="running", text=result.text, session_id=result.session_id, turn_id=result.turn_id)
    if isinstance(result, Blocked):
        return ImprovementResponse(status="blocked", text=result.text, session_id=result.session_id, turn_id=result.turn_id)
    return ImprovementResponse(status="failed", text="Resultado desconhecido do agente.")
