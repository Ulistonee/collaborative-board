<script setup lang="ts">
import { onMounted, onUnmounted, ref } from 'vue'
import { HubConnectionBuilder, HubConnectionState, type HubConnection } from '@microsoft/signalr'

const text = ref('')
const messages = ref<string[]>([])
const status = ref('подключение…')

let connection: HubConnection

onMounted(async () => {
  connection = new HubConnectionBuilder().withUrl('/hub').withAutomaticReconnect().build()

  connection.on('message', (msg: string) => {
    messages.value.push(msg)
  })

  connection.onreconnecting(() => (status.value = 'переподключение…'))
  connection.onreconnected(() => (status.value = 'подключено'))
  connection.onclose(() => (status.value = 'отключено'))

  try {
    await connection.start()
    status.value = 'подключено'
  } catch (e) {
    status.value = 'ошибка подключения'
    console.error(e)
  }
})

onUnmounted(() => {
  connection?.stop()
})

async function send() {
  const value = text.value.trim()
  if (!value || connection.state !== HubConnectionState.Connected) return
  await connection.invoke('Send', value)
  text.value = ''
}
</script>

<template>
  <main class="mx-auto max-w-md p-6">
    <h1 class="mb-1 text-2xl font-semibold">SignalR тест</h1>
    <p class="mb-4 text-sm text-gray-500">Статус: {{ status }}</p>

    <form class="mb-4 flex gap-2" @submit.prevent="send">
      <input
        v-model="text"
        class="flex-1 rounded border border-gray-300 px-3 py-2"
        placeholder="Сообщение"
      />
      <button class="rounded bg-blue-600 px-4 py-2 text-white hover:bg-blue-700">Отправить</button>
    </form>

    <ul class="space-y-1">
      <li v-for="(m, i) in messages" :key="i" class="rounded bg-gray-100 px-3 py-2">{{ m }}</li>
    </ul>
  </main>
</template>
