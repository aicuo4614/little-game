<script setup>
import { ref } from 'vue'
defineProps({ src: String, caption: String })
const dialog = ref(null)
function open() { dialog.value?.showModal() }
function close() { dialog.value?.close() }
</script>

<template>
  <div class="figure-pair">
    <div class="figure-copy"><slot /></div>
    <figure>
      <button class="figure-open" @click="open" :aria-label="`放大图片：${caption}`">
        <img :src="src" :alt="caption" loading="lazy" />
      </button>
      <figcaption>{{ caption }} 点击图片可放大。</figcaption>
    </figure>
    <dialog ref="dialog" class="image-dialog" @click="close">
      <button class="dialog-close" @click="close" aria-label="关闭原图">关闭</button>
      <img :src="src" :alt="caption" @click.stop />
      <p>{{ caption }}</p>
    </dialog>
  </div>
</template>
