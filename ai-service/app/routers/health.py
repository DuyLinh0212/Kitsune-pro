from enum import Enum
from fastapi import APIRouter
from pydantic import BaseModel

from app.core.config import load_service_settings

router = APIRouter(tags=["AI Health"])


class ServiceHealthStatus(str, Enum):
    HEALTHY = "healthy"
    DEGRADED = "degraded"


class AiHealthResponse(BaseModel):
    service: str
    status: ServiceHealthStatus
    environment: str
    database_configured: bool


@router.get("/health", response_model=AiHealthResponse)
def get_ai_service_health() -> AiHealthResponse:
    settings = load_service_settings()
    return AiHealthResponse(
        service="kitsune-ai-service",
        status=ServiceHealthStatus.HEALTHY,
        environment=settings.ai_service_env.value,
        database_configured=bool(settings.database_url),
    )
