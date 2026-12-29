
import { useState } from 'react'
import StaffRequests from './StaffRequests'

function StaffDashboard() {
  const [showRequests, setShowRequests] = useState(false)

  const handleLogout = () => {
    localStorage.removeItem('token')
    localStorage.removeItem('role')
    localStorage.removeItem('username')
    window.location.reload()
  }

  return (
    <div className="page">
      <div className="login-card">
        <h1>Personel Paneli</h1>

        <p>Otel Yönetim Sistemi</p>

        <h3>Hoş geldiniz, Personel!</h3>

        <button
          className="submit-button"
          onClick={() => setShowRequests(!showRequests)}
        >
          {showRequests ? 'Paneli Gizle' : 'Misafir Taleplerini Görüntüle'}
        </button>

        <button
          className="submit-button"
          onClick={handleLogout}
        >
          Çıkış Yap
        </button>
      </div>

      {showRequests && <StaffRequests />}
    </div>
  )
}

export default StaffDashboard
