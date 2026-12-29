
import { useState } from 'react'
import api from './api'
import GuestDashboard from './pages/GuestDashboard'
import './App.css'
import StaffDashboard from './pages/StaffDashboard'

function App() {
  const [isRegister, setIsRegister] = useState(false)
  const [isLoggedIn, setIsLoggedIn] = useState(
    !!localStorage.getItem('token')
  )

  const [fullName, setFullName] = useState('')
  const [roomNumber, setRoomNumber] = useState('')
  const [username, setUsername] = useState('')
  const [password, setPassword] = useState('')
  const [loading, setLoading] = useState(false)

  const handleSubmit = async (e) => {
    e.preventDefault()
    setLoading(true)

    try {
      if (isRegister) {
        await api.post('/auth/register', {
          fullName,
          roomNumber,
          username,
          password
        })

        alert('Kayıt başarılı! Şimdi giriş yapabilirsiniz.')
        setIsRegister(false)
        setFullName('')
        setRoomNumber('')
        setUsername('')
        setPassword('')
      } else {
        const response = await api.post('/auth/login', {
          username,
          password
        })

        localStorage.setItem('token', response.data.token)
        localStorage.setItem('role', response.data.role)
        localStorage.setItem('username', username)

        setIsLoggedIn(true)
      }
    } catch (error) {
      console.error(error.response?.data)
      alert(
        error.response?.data?.message ||
        'İşlem başarısız oldu. Bilgilerinizi kontrol edin.'
      )
    } finally {
      setLoading(false)
    }
  }

  if (isLoggedIn) {
    const role = localStorage.getItem('role')

    if (role === 'Staff') {
      return <StaffDashboard />
    }

    return <GuestDashboard />
  }

  return (
    <div className="page">
      <div className="login-card">

        <div className="logo">H</div>

        <h1>HotelManagement</h1>
        <p className="subtitle">
          Otel Hizmet ve Talep Yönetim Sistemi
        </p>

        <div className="tabs">
          <button
            type="button"
            className={!isRegister ? 'active' : ''}
            onClick={() => setIsRegister(false)}
          >
            Giriş Yap
          </button>

          <button
            type="button"
            className={isRegister ? 'active' : ''}
            onClick={() => setIsRegister(true)}
          >
            Kayıt Ol
          </button>
        </div>

        <form onSubmit={handleSubmit}>

          {isRegister && (
            <>
              <label>Ad Soyad</label>
              <input
                type="text"
                placeholder="Adınızı ve soyadınızı girin"
                value={fullName}
                onChange={(e) => setFullName(e.target.value)}
                required
              />

              <label>Oda Numarası</label>
              <input
                type="text"
                placeholder="Oda numaranızı girin"
                value={roomNumber}
                onChange={(e) => setRoomNumber(e.target.value)}
                required
              />
            </>
          )}

          <label>Kullanıcı Adı</label>
          <input
            type="text"
            placeholder="Kullanıcı adınızı girin"
            value={username}
            onChange={(e) => setUsername(e.target.value)}
            required
          />

          <label>Şifre</label>
          <input
            type="password"
            placeholder="Şifrenizi girin"
            value={password}
            onChange={(e) => setPassword(e.target.value)}
            required
          />

          <button
            type="submit"
            className="submit-button"
            disabled={loading}
          >
            {loading
              ? 'Lütfen bekleyin...'
              : isRegister
                ? 'Kayıt Ol'
                : 'Giriş Yap'}
          </button>

        </form>

        <p className="footer">
          HotelManagement © 2026
        </p>

      </div>
    </div>
  )
}

export default App
