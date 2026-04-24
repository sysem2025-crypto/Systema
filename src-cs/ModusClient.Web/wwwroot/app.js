const protocolSelect = document.getElementById("protocol");
const portInput = document.getElementById("port");
const timeoutMsInput = document.getElementById("timeoutMs");

const sessionMessage = document.getElementById("sessionMessage");
const sessionChip = document.getElementById("sessionChip");
const activeProtocol = document.getElementById("activeProtocol");
const connectionState = document.getElementById("connectionState");
const socketTargetState = document.getElementById("socketTargetState");
const remoteEndpointState = document.getElementById("remoteEndpointState");
const instantValues = document.getElementById("instantValues");
const txLog = document.getElementById("txLog");
const rxLog = document.getElementById("rxLog");

const startButton = document.getElementById("startButton");
const stopButton = document.getElementById("stopButton");
const readButton = document.getElementById("readButton");

const state = {
    protocol: "Genius",
    port: 4059,
    timeoutMs: 2000
};

function setBusy(isBusy) {
    startButton.disabled = isBusy;
    stopButton.disabled = isBusy;
    readButton.disabled = isBusy;
    protocolSelect.disabled = isBusy;
}

function updateSession(message, listening, connected, protocol) {
    sessionMessage.textContent = message;
    sessionChip.textContent = listening ? (connected ? "Device connesso" : "In ascolto") : "Listener fermo";
    sessionChip.className = `status-chip ${listening ? "status-chip--ok" : "status-chip--idle"}`;
    activeProtocol.textContent = protocol || "Nessuno";
    connectionState.textContent = listening ? (connected ? "Operativa" : "In ascolto") : "Inattiva";
}

function updateSocketTarget(text) {
    socketTargetState.textContent = text || "-";
}

function updateRemoteEndpoint(text) {
    remoteEndpointState.textContent = text || "-";
}

function formatInstantValues(values) {
    if (!values) {
        return "Nessun dato letto.";
    }

    return [
        `Pressure: ${values.pressure}`,
        `Temperature: ${values.temperature}`,
        `Z: ${values.z}`,
        `C: ${values.c}`,
        `Vm: ${values.vm}`,
        `Vb: ${values.vb}`,
        `Ve: ${values.ve}`
    ].join("\n");
}

protocolSelect.addEventListener("change", () => {
    state.protocol = protocolSelect.value;
    instantValues.textContent = "Nessun dato letto.";
    txLog.textContent = "Nessun comando trasmesso.";
    rxLog.textContent = "Nessuna risposta ricevuta.";
});

startButton.addEventListener("click", async () => {
    setBusy(true);
    try {
        const response = await fetch("/api/listen/start", {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify({
                protocol: protocolSelect.value,
                port: Number(portInput.value || 0),
                timeoutMs: Number(timeoutMsInput.value || 0)
            })
        });

        const data = await response.json();
        updateSession(data.message, data.isListening, data.isConnected, data.activeProtocol);
        updateSocketTarget(data.socketTarget);
        updateRemoteEndpoint(data.remoteEndpoint);
    } finally {
        setBusy(false);
    }
});

stopButton.addEventListener("click", async () => {
    setBusy(true);
    try {
        const response = await fetch("/api/listen/stop", { method: "POST" });
        const data = await response.json();
        updateSession(data.message, data.isListening, data.isConnected, data.activeProtocol);
        updateSocketTarget("");
        updateRemoteEndpoint("");
        instantValues.textContent = "Nessun dato letto.";
        txLog.textContent = "Nessun comando trasmesso.";
        rxLog.textContent = "Nessuna risposta ricevuta.";
    } finally {
        setBusy(false);
    }
});

readButton.addEventListener("click", async () => {
    setBusy(true);
    try {
        const response = await fetch("/api/read-values", { method: "POST" });
        const data = await response.json();
        updateSession(data.message, data.isListening, data.isConnected, data.activeProtocol);
        updateSocketTarget(data.socketTarget || socketTargetState.textContent);
        updateRemoteEndpoint(data.remoteEndpoint || remoteEndpointState.textContent);
        instantValues.textContent = formatInstantValues(data.instantValues);
        txLog.textContent = data.txLog || "Nessun comando trasmesso.";
        rxLog.textContent = data.rxLog || "Nessuna risposta ricevuta.";
    } finally {
        setBusy(false);
    }
});

window.addEventListener("load", async () => {
    portInput.value = state.port;
    timeoutMsInput.value = state.timeoutMs;

    const response = await fetch("/api/state");
    const data = await response.json();
    updateSession("Pronto.", data.isListening, data.isConnected, data.activeProtocol);
    updateSocketTarget(data.socketTarget);
    updateRemoteEndpoint(data.remoteEndpoint);
});
