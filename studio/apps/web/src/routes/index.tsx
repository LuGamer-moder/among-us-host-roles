import { useState } from "react";
import type { FormEvent } from "react";
import { createFileRoute } from "@tanstack/react-router";

type ChatMessage = {
  role: "user" | "agent";
  text: string;
};

type ImprovementResponse = {
  text?: string | null;
  error?: string;
};

const Home = () => {
  const [messages, setMessages] = useState<ChatMessage[]>([]);
  const [input, setInput] = useState("");
  const [loading, setLoading] = useState(false);

  const send = async (event: FormEvent) => {
    event.preventDefault();
    const text = input.trim();
    if (!text || loading) return;

    setLoading(true);
    setMessages((current) => [...current, { role: "user", text }]);
    setInput("");

    try {
      const response = await fetch("/api/improvements", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ message: text }),
      });
      const data = (await response.json()) as ImprovementResponse;
      const agentText = data.text ?? data.error ?? "Sem resposta do agente.";
      setMessages((current) => [...current, { role: "agent", text: agentText }]);
    } catch {
      setMessages((current) => [...current, { role: "agent", text: "Erro ao contactar o agente." }]);
    } finally {
      setLoading(false);
    }
  };

  return (
    <main className="mx-auto flex min-h-full max-w-2xl flex-col gap-4 p-8">
      <h1 className="text-2xl font-semibold">Among Us Improver</h1>
      <p className="text-sm">Pede uma melhoria específica e o agente responde com um plano ou resultado.</p>
      <div className="flex flex-col gap-2">
        {messages.map((message, index) => (
          <div key={index} className="rounded border p-3">
            <strong>{message.role === "user" ? "Tu" : "Agente"}: </strong>
            {message.text}
          </div>
        ))}
      </div>
      <form onSubmit={send} className="flex gap-2">
        <input
          value={input}
          onChange={(event) => setInput(event.target.value)}
          placeholder="Ex.: melhora o Doctor"
          className="flex-1 rounded border p-2"
          disabled={loading}
        />
        <button type="submit" className="rounded border px-4 py-2" disabled={loading || !input.trim()}>
          {loading ? "A trabalhar..." : "Enviar"}
        </button>
      </form>
    </main>
  );
};

export const Route = createFileRoute("/")({
  component: Home,
});
