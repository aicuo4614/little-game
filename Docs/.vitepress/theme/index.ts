import DefaultTheme from 'vitepress/theme'
import FigurePair from './FigurePair.vue'
import './style.css'

export default {
  extends: DefaultTheme,
  enhanceApp({ app }) { app.component('FigurePair', FigurePair) }
}
