
import { useState } from 'react'
import api from '../api'

function CreateRequest({ onBack, initialType }) {
  const [requestType, setRequestType] = useState(initialType || 'Temizlik')
  const [description, setDescription] = useState('')
  const [loading, setLoading] = useState(false)

  const handleSubmit = async (e) => {
    e.preventDefault()
    setLoading(true)

    try {
      await api.post('/requests', {
        requestType,
        description
      })

      alert('Talebiniz başarıyla oluşturuldu!')
      setDescription('')
      onBack()
    } catch (error) {
      console.error(error.response?.data)
      alert(
        error.response?.data?.message ||
        'Talep oluşturulamadı. Lütfen tekrar deneyin.'
      )
    } finally {
      setLoading(false)
    }
  }

  return (
    <div className="page">
      <div className="login-card">

        <h1>Yeni Talep Oluştur</h1>
        <p className="subtitle">
          İhtiyacınız olan otel hizmetini seçin.
        </p>

        <form onSubmit={handleSubmit}>

          <label>Talep Türü</label>
          <select
            value={requestType}
            onChange={(e) => setRequestType(e.target.value)}
          >
            <option value="Temizlik">Temizlik</option>
            <option value="Teknik Destek">Teknik Destek</option>
            <option value="İkram">İkram</option>
          </select>

          <label>Açıklama</label>
          <textarea
            placeholder="Talebinizi açıklayın..."
            value={description}
            onChange={(e) => setDescription(e.target.value)}
            required
            minLength={10}
            maxLength={500}
          />

          <button
            type="submit"
            className="submit-button"
            disabled={loading}
          >
            {loading ? 'Gönderiliyor...' : 'Talebi Gönder'}
          </button>

        </form>

        <button
          type="button"
          className="back-button"
          onClick={onBack}
        >
          Geri Dön
        </button>

      </div>
    </div>
  )
}

export default CreateRequest
