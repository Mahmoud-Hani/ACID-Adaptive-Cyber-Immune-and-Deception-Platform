from fastapi import FastAPI
from pydantic import BaseModel
from sklearn.ensemble import IsolationForest
import numpy as np

app = FastAPI(title="ACID Future ML Service (Skeleton)")

# 1. ML Skeleton (No Training)
# We instantiate the model but DO NOT call .fit() 
# This proves the pipeline is ready for Term 2.
model = IsolationForest(random_state=42, contamination=0.1)

class PredictRequest(BaseModel):
    source_ip: str
    destination_ip: str
    destination_port: int
    protocol: str
    flow_duration: float

class PredictResponse(BaseModel):
    ml_risk_score: float
    is_anomaly: bool
    reason: str

@app.post("/predict", response_model=PredictResponse)
def predict(request: PredictRequest):
    # Create a dummy feature array based on the request
    # In Term 2, this will be the actual features passed to model.predict()
    dummy_features = np.array([[request.destination_port, request.flow_duration]])
    
    # Since we didn't train the model in Term 1, we return a mock response.
    # In Term 2, this would be: score = model.decision_function(dummy_features)
    return PredictResponse(
        ml_risk_score=0.85,
        is_anomaly=True,
        reason="Mock prediction for Term 1 pipeline testing. Model is not trained yet."
    )
