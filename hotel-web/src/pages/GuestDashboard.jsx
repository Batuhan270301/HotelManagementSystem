
import { useState } from 'react'
import CreateRequest from './CreateRequest'
import MyRequests from './MyRequests'

function GuestDashboard() {
  const username = localStorage.getItem('username')
  const [selectedType, setSelectedType] = useState(null)
  const [showRequests, setShowRequests] = useState(false)

  const handleLogout = () => {
    localStorage.removeItem('token')
    localStorage.removeItem('role')
    localStorage.removeItem('username')
    window.location.reload()
  }

  if (selectedType) {
    return (
      <CreateRequest
        initialType={selectedType}
        onBack={() => setSelectedType(null)}
      />
    )
  }

  if (showRequests) {
    return (
      <MyRequests
        onBack={() => setShowRequests(false)}
      />
    )
  }

  return (
    <div className="page">
      <div className="login-card dashboard-card">

        <div className="logo">H</div>

        <h1>Hoş Geldiniz</h1>

        <p className="subtitle">
          HotelManagement Misafir Paneli
        </p>

        <h2>Merhaba {username || 'Değerli Misafir'}!</h2>

        <div className="dashboard-menu">
          <button onClick={() => setSelectedType('Temizlik')}>
            Temizlik Talebi
          </button>

          <button onClick={() => setSelectedType('Teknik Destek')}>
            Teknik Destek
          </button>

          <button onClick={() => setSelectedType('İkram')}>
            İkram Talebi
          </button>

          <button onClick={() => setShowRequests(true)}>
            Taleplerim
          </button>
        </div>

        <button
          className="submit-button"
          onClick={handleLogout}
        >
          Çıkış Yap
        </button>

      </div>
    </div>
  )
}

export default GuestDashboard
