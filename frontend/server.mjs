import bcrypt from 'bcryptjs'
import cors from 'cors'
import express from 'express'
import jwt from 'jsonwebtoken'
import path from 'node:path'
import { fileURLToPath } from 'node:url'
import pg from 'pg'

const __dirname = path.dirname(fileURLToPath(import.meta.url))
const distDir = path.join(__dirname, 'dist')
const port = Number(process.env.PORT || 3000)
const signingKey =
  process.env.ENTERPRISEPLATFORM_AUTH_SIGNING_KEY?.trim() ||
  'dev-only-signing-key-change-me-32chars!!'

/** Aceita URI postgres://… ou formato Npgsql (Host=…;Username=…). */
function resolveConnectionString(raw) {
  const value = raw?.trim() || ''
  if (!value) return ''
  if (/^postgres(ql)?:\/\//i.test(value)) return value

  const map = {}
  for (const part of value.split(';')) {
    const eq = part.indexOf('=')
    if (eq <= 0) continue
    map[part.slice(0, eq).trim().toLowerCase()] = part.slice(eq + 1).trim()
  }

  const host = map.host || map.server
  const database = map.database || map['initial catalog']
  const user = map.username || map.user || map.userid
  const password = map.password || map.pwd
  const portNum = map.port || '5432'
  if (!host || !database || !user) return value

  const sslMode = (map['ssl mode'] || map.sslmode || 'require').toLowerCase()
  const ssl = sslMode === 'disable' ? '' : '?sslmode=require'
  return `postgresql://${encodeURIComponent(user)}:${encodeURIComponent(password || '')}@${host}:${portNum}/${encodeURIComponent(database)}${ssl}`
}

const connectionString = resolveConnectionString(process.env.ENTERPRISEPLATFORM_CONNECTION_STRING)

const SEED = {
  email: 'admin@enterprise.local',
  password: 'ChangeMe!123',
  displayName: 'Admin Inicial',
  jobTitle: 'Administração',
}

const pool = connectionString
  ? new pg.Pool({ connectionString, max: 5, ssl: { rejectUnauthorized: false } })
  : null

const memoryUsers = new Map()

async function sql(text, params = []) {
  if (!pool) return { rows: [] }
  return pool.query(text, params)
}

async function ensureFoundation() {
  if (!pool) {
    if (!memoryUsers.has(SEED.email)) {
      const hash = await bcrypt.hash(SEED.password, 10)
      memoryUsers.set(SEED.email, {
        id: 1,
        displayName: SEED.displayName,
        email: SEED.email,
        jobTitle: SEED.jobTitle,
        passwordHash: hash,
        status: 'active',
      })
    }
    console.log('[bootstrap] memória (sem ENTERPRISEPLATFORM_CONNECTION_STRING)')
    return
  }

  await sql(`
    CREATE TABLE IF NOT EXISTS public."Organizations" (
      "OrganizationId" BIGSERIAL PRIMARY KEY,
      "Name" TEXT NOT NULL,
      "Status" TEXT NOT NULL DEFAULT 'active',
      "CreatedAt" TIMESTAMPTZ NOT NULL DEFAULT now(),
      "CreatedUserId" BIGINT NULL,
      "UpdatedAt" TIMESTAMPTZ NOT NULL DEFAULT now(),
      "UpdatedUserId" BIGINT NULL,
      "DeletedAt" TIMESTAMPTZ NULL
    );
    CREATE TABLE IF NOT EXISTS public."Users" (
      "UserId" BIGSERIAL PRIMARY KEY,
      "OrganizationId" BIGINT NULL REFERENCES public."Organizations"("OrganizationId"),
      "DisplayName" TEXT NOT NULL,
      "Email" TEXT NOT NULL,
      "PasswordHash" TEXT NOT NULL,
      "JobTitle" TEXT NOT NULL DEFAULT '',
      "Status" TEXT NOT NULL DEFAULT 'active',
      "CreatedAt" TIMESTAMPTZ NOT NULL DEFAULT now(),
      "CreatedUserId" BIGINT NULL,
      "UpdatedAt" TIMESTAMPTZ NOT NULL DEFAULT now(),
      "UpdatedUserId" BIGINT NULL,
      "DeletedAt" TIMESTAMPTZ NULL
    );
    CREATE UNIQUE INDEX IF NOT EXISTS "UX_Users_Email_Active"
      ON public."Users" (lower("Email"))
      WHERE "DeletedAt" IS NULL;
  `)

  const existing = await sql(
    `SELECT "UserId" FROM public."Users" WHERE lower("Email") = lower($1) AND "DeletedAt" IS NULL LIMIT 1`,
    [SEED.email],
  )

  const hash = await bcrypt.hash(SEED.password, 10)
  if (existing.rows.length === 0) {
    const org = await sql(
      `INSERT INTO public."Organizations" ("Name", "Status", "CreatedAt", "UpdatedAt")
       VALUES ($1, 'active', now(), now()) RETURNING "OrganizationId"`,
      ['Enterprise Platform'],
    )
    await sql(
      `INSERT INTO public."Users"
        ("OrganizationId", "DisplayName", "Email", "PasswordHash", "JobTitle", "Status", "CreatedAt", "UpdatedAt")
       VALUES ($1, $2, $3, $4, $5, 'active', now(), now())`,
      [org.rows[0].OrganizationId, SEED.displayName, SEED.email, hash, SEED.jobTitle],
    )
    console.log('[bootstrap] usuário seed criado')
  } else {
    // Garante hash bcrypt compatível com este server (.NET Identity antigo → bcrypt).
    await sql(
      `UPDATE public."Users" SET "PasswordHash" = $1, "UpdatedAt" = now()
       WHERE lower("Email") = lower($2) AND "DeletedAt" IS NULL`,
      [hash, SEED.email],
    )
    console.log('[bootstrap] usuário seed atualizado (bcrypt)')
  }
}

async function findByEmail(email) {
  if (!pool) return memoryUsers.get(email.toLowerCase()) || null
  const { rows } = await sql(
    `SELECT "UserId" AS id, "DisplayName" AS "displayName", "Email" AS email,
            "JobTitle" AS "jobTitle", "PasswordHash" AS "passwordHash", "Status" AS status
     FROM public."Users"
     WHERE lower("Email") = lower($1) AND "DeletedAt" IS NULL
     LIMIT 1`,
    [email],
  )
  return rows[0] || null
}

async function findById(id) {
  if (!pool) {
    for (const user of memoryUsers.values()) {
      if (user.id === id) return user
    }
    return null
  }
  const { rows } = await sql(
    `SELECT "UserId" AS id, "DisplayName" AS "displayName", "Email" AS email,
            "JobTitle" AS "jobTitle", "Status" AS status
     FROM public."Users"
     WHERE "UserId" = $1 AND "DeletedAt" IS NULL
     LIMIT 1`,
    [id],
  )
  return rows[0] || null
}

function ok(data, message = 'Operação realizada com sucesso.') {
  return { success: true, message, timestamp: new Date().toISOString(), data, errors: null }
}

function fail(message, errors = null) {
  return { success: false, message, timestamp: new Date().toISOString(), data: null, errors }
}

const app = express()
app.use(cors({ origin: true, credentials: true }))
app.use(express.json())

app.get('/api/health', (_req, res) => {
  res.json(ok({ status: 'ok', db: pool ? 'neon' : 'memory' }))
})

app.post('/api/auth/login', async (req, res) => {
  try {
    const email = String(req.body?.email || '').trim().toLowerCase()
    const password = String(req.body?.password || '')
    if (!email || !password) {
      return res.status(400).json(fail('Erros de validação.', ['E-mail e senha são obrigatórios.']))
    }

    const user = await findByEmail(email)
    if (!user || user.status !== 'active') {
      return res.status(401).json(fail('E-mail ou senha inválidos.'))
    }

    const valid = await bcrypt.compare(password, user.passwordHash)
    if (!valid) return res.status(401).json(fail('E-mail ou senha inválidos.'))

    const expiresAtUtc = new Date(Date.now() + 8 * 60 * 60 * 1000)
    const token = jwt.sign(
      { sub: String(user.id), email: user.email, name: user.displayName, job_title: user.jobTitle },
      signingKey,
      { expiresIn: '8h', issuer: 'enterpriseplatform', audience: 'enterpriseplatform' },
    )

    return res.json(
      ok(
        {
          token,
          expiresAtUtc: expiresAtUtc.toISOString(),
          user: {
            id: Number(user.id),
            displayName: user.displayName,
            email: user.email,
            jobTitle: user.jobTitle,
          },
        },
        'Login realizado.',
      ),
    )
  } catch (error) {
    console.error('[login]', error)
    return res.status(500).json(fail('Falha interna no login.'))
  }
})

app.get('/api/auth/me', async (req, res) => {
  try {
    const header = req.headers.authorization || ''
    const token = header.startsWith('Bearer ') ? header.slice(7) : ''
    if (!token) return res.status(401).json(fail('Token inválido.'))

    const payload = jwt.verify(token, signingKey, {
      issuer: 'enterpriseplatform',
      audience: 'enterpriseplatform',
    })
    const userId = Number(payload.sub)
    const user = await findById(userId)
    if (!user) return res.status(401).json(fail('Sessão inválida.'))

    return res.json(
      ok({
        id: Number(user.id),
        displayName: user.displayName,
        email: user.email,
        jobTitle: user.jobTitle,
      }),
    )
  } catch (error) {
    console.error('[me]', error)
    return res.status(401).json(fail('Sessão inválida.'))
  }
})

app.use(express.static(distDir))
app.use((req, res, next) => {
  if (req.method !== 'GET' && req.method !== 'HEAD') return next()
  if (req.path.startsWith('/api/')) return next()
  res.sendFile(path.join(distDir, 'index.html'))
})

await ensureFoundation()
app.listen(port, '0.0.0.0', () => {
  console.log(`[server] http://0.0.0.0:${port} db=${pool ? 'neon' : 'memory'}`)
})
