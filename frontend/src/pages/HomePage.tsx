import { Navigate } from 'react-router-dom'
import { useAuth } from '../auth/AuthContext'

function greetingForNow() {
  const hour = new Date().getHours()
  if (hour < 12) return 'Bom dia'
  if (hour < 18) return 'Boa tarde'
  return 'Boa noite'
}

export default function HomePage() {
  const { user, loading, logout } = useAuth()

  if (loading) {
    return (
      <div className="app-shell">
        <p className="muted">Carregando sessão…</p>
      </div>
    )
  }

  if (!user) return <Navigate to="/login" replace />

  const today = new Intl.DateTimeFormat('pt-BR', {
    weekday: 'long',
    day: 'numeric',
    month: 'long',
  }).format(new Date())

  return (
    <div className="app-shell">
      <aside className="rail" aria-label="Navegação">
        <p className="brand-mark">Enterprise Platform</p>
        <nav>
          <a className="nav-item active" href="/">
            Início
          </a>
        </nav>
        <button type="button" className="ghost" onClick={logout}>
          Sair
        </button>
      </aside>

      <main className="home-main">
        <header className="topbar">
          <p className="eyebrow">Hoje</p>
          <div className="profile">
            <span>
              {user.displayName}
              {user.jobTitle ? ` · ${user.jobTitle}` : ''}
            </span>
          </div>
        </header>

        <section className="home-hero">
          <p className="eyebrow">Visão geral</p>
          <h1>
            {greetingForNow()}, {user.displayName.split(' ')[0]}
          </h1>
          <p className="lede">
            Sessão autenticada via API. Prioridades e comunicação entram nas próximas iterações —{' '}
            {today}.
          </p>
        </section>

        <section className="home-grid" aria-label="Resumo">
          <article className="surface">
            <h2>Integração</h2>
            <p>Login e `/api/auth/me` respondendo para {user.email}.</p>
          </article>
          <article className="surface">
            <h2>Próximo</h2>
            <p>Conversas, equipes e o restante do shell corporativo.</p>
          </article>
        </section>
      </main>
    </div>
  )
}
