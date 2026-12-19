from fastapi import FastAPI
from fastapi.middleware.cors import CORSMiddleware

from app.core.config import load_service_settings
from app.routers.health import router as health_router


def create_ai_application() -> FastAPI:
    settings = load_service_settings()

    application = FastAPI(
        title="Kitsune AI Service",
        version="1.0.0",
        description="AI-assisted Japanese study, JLPT generation, and Kanji insight microservice.",
    )

    application.add_middleware(
        CORSMiddleware,
        allow_origins=settings.allowed_origins_list,
        allow_credentials=True,
        allow_methods=["*"],
        allow_headers=["*"],
    )

    application.include_router(health_router, prefix="/api/ai")
    return application


app = create_ai_application()
