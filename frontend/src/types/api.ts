export interface AuthUser {
  id: string
  email: string
}
export interface AuthResponse {
  accessToken: string
  expiresAtUtc: string
  user: AuthUser
}
export interface Contact {
  id: string
  name: string
  email: string
  phone: string
  isFavorite: boolean
  createdAtUtc: string
  updatedAtUtc: string
}
export interface ContactPage {
  items: Contact[]
  page: number
  pageSize: number
  totalCount: number
  totalPages: number
}
export interface ContactInput {
  name: string
  email: string
  phone: string
}
export interface ContactQuery {
  search?: string
  page: number
  pageSize: number
  sortBy: 'name' | 'email' | 'phone' | 'createdAt' | 'updatedAt'
  sortDirection: 'asc' | 'desc'
  favoritesOnly?: boolean
}
export interface ApiProblem {
  status?: number
  title?: string
  detail?: string
}
