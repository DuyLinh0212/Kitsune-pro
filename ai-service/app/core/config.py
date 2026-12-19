from enum import Enum
from functools import lru_cache
from pydantic_settings import BaseSettings, SettingsConfigDict


class AiServiceEnvironment(str, Enum):
    DEVELOPMENT = "development"
    STAGING = "staging"
    PRODUCTION = "production"


class AiServiceSettings(BaseSettings):
    model_config = SettingsConfigDict(env_file=".env", env_file_encoding="utf-8", extra="ignore")

    ai_service_env: AiServiceEnvironment = AiServiceEnvironment.DEVELOPMENT
    ai_service_host: str = "0.0.0.0"
    ai_service_port: int = 8000
    ai_service_cors_origins: str = "http://localhost:5173,http://localhost:5174"
    database_url: str = ""

    @property
    def allowed_origins_list(self) -> list[str]:
        return [origin.strip() for origin in self.ai_service_cors_origins.split(",") if origin.strip()]


@lru_cache
def load_service_settings() -> AiServiceSettings:
    return AiServiceSettings()
