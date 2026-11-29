import { useState } from 'react'
import './App.css'

const navItems = [
  { id: 'overview', label: 'Início' },
  { id: 'conversations', label: 'Conversas' },
  { id: 'teams', label: 'Equipes' },
  { id: 'directory', label: 'Diretório' },
  { id: 'settings', label: 'Preferências' },
] as const

type NavId = (typeof navItems)[number]['id']

const copy: Record<NavId, { title: string; body: string }> = {
  overview: {
    title: 'Visão geral',
    body: 'Shell inicial da plataforma corporativa. Equipes, atividade e atalhos entram nas próximas iterações.',
  },
  conversations: {
    title: 'Conversas',
    body: 'Área para DMs e grupos livres — lista de chats só neste contexto.',
  },
  teams: {
    title: 'Equipes',
    body: 'Estrutura organizacional e espaços associados, sem misturar conversas privadas.',
  },
  directory: {
    title: 'Diretório',
    body: 'Consulta de colaboradores e unidades, conforme permissões.',
  },
  settings: {
    title: 'Preferências',
    body: 'Preferências do colaborador. Configuração de ambiente (connection string) fica no host via variável de ambiente.',
  },
}

function App() {
  const [active, setActive] = useState<NavId>('overview')
  const section = copy[active]

  return (
    <div className="shell">
      <nav className="rail" aria-label="Navegação principal">
        <div className="brand-mark" aria-hidden="true" />
        {navItems.map((item) => (
          <button
            key={item.id}
            type="button"
            className="rail-btn"
            aria-current={active === item.id ? 'page' : undefined}
            aria-label={item.label}
            title={item.label}
            onClick={() => setActive(item.id)}
          >
            <span>{item.label.slice(0, 1)}</span>
          </button>
        ))}
      </nav>

      <div className="main">
        <header className="topbar">
          <div>
            <h1>Enterprise Platform</h1>
            <p>Comunicação corporativa — estrutura inicial</p>
          </div>
        </header>

        <main className="content" key={active}>
          <section className="panel">
            <h2>{section.title}</h2>
            <p>{section.body}</p>
          </section>
        </main>
      </div>
    </div>
  )
}

export default App
