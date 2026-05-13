from fastapi import FastAPI
from pydantic import BaseModel
import os

app = FastAPI(
    title="The Silicon Career Architect AI Service",
    version="0.1.0",
    description="Placeholder AI microservice for RAG, scraping, and grading workflows."
)


class AiTaskRequest(BaseModel):
    task_type: str
    payload: dict


@app.get("/health")
def health() -> dict:
    return {
        "status": "ok",
        "service": "ai-service",
        "environment": os.getenv("AI_SERVICE_ENV", "unknown")
    }


@app.post("/ai/tasks")
def enqueue_ai_task(request: AiTaskRequest) -> dict:
    return {
        "accepted": True,
        "task_type": request.task_type,
        "message": "Placeholder endpoint. Connect worker queue and model pipeline later."
    }
