import { useState } from "react";
import api from "../services/api";
import "../styles/cadastro.css";

export default function Cadastro() {
  const [nome, setNome] = useState("");
  const [email, setEmail] = useState("");
  const [senha, setSenha] = useState("");
  const [mensagem, setMensagem] = useState("");
  const [loading, setLoading] = useState(false);

  async function handleSubmit(e) {
    e.preventDefault();
    setLoading(true);
    setMensagem("");

    try {
      await api.post("/api/usuarios", {
        nome,
        email,
        senha,
      });

      setMensagem("✅ Usuário cadastrado com sucesso!");
      setNome("");
      setEmail("");
      setSenha("");
    } catch (err) {
      setMensagem("❌ Erro ao cadastrar usuário");
    } finally {
      setLoading(false);
    }
  }

  return (
    <div className="container">
      <div className="lightning-bolt"></div>
      <div className="lightning-bolt"></div>
      <div className="lightning-bolt"></div>
      
      <form className="card" onSubmit={handleSubmit}>
        <h2>Cadastro de Usuário</h2>

        <input
          type="text"
          placeholder="Nome"
          value={nome}
          onChange={(e) => setNome(e.target.value)}
          required
        />

        <input
          type="email"
          placeholder="E-mail"
          value={email}
          onChange={(e) => setEmail(e.target.value)}
          required
        />

        <input
          type="password"
          placeholder="Senha"
          value={senha}
          onChange={(e) => setSenha(e.target.value)}
          required
        />

        <button type="submit" disabled={loading}>
          {loading ? "Cadastrando..." : "Cadastrar"}
        </button>

        {mensagem && <p className="mensagem">{mensagem}</p>}
      </form>
    </div>
  );
}
