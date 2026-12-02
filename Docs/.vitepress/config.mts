import { defineConfig } from 'vitepress'
import { groups } from '../../Tools/Docs/catalog.mjs'

export default defineConfig({
  lang:'zh-CN', title:'Little Game 战斗手册', description:'自走棋规则、配表与 Unity 实图',
  srcDir:'Handbook', srcExclude:['public/**'], cleanUrls:true, lastUpdated:true,
  themeConfig:{
    nav:[{text:'手册首页',link:'/'},{text:'羁绊',link:'/heroes/synergy-design'},{text:'招募概率',link:'/generated/probabilities'},{text:'维护流程',link:'/workflow'}],
    sidebar:groups.map(([text, pages]) => ({text, collapsed:false, items:pages.map(([text, link]) => ({text,link:'/'+link}))})),
    search:{provider:'local',options:{locales:{root:{translations:{button:{buttonText:'搜索规则',buttonAriaLabel:'搜索规则'},modal:{noResultsText:'没有找到内容',resetButtonTitle:'清空',displayDetails:'显示详情',footer:{selectText:'选择',navigateText:'切换',closeText:'关闭'}}}}}}},
    outline:{label:'本页内容',level:[2,3]}, docFooter:{prev:'上一篇',next:'下一篇'},
    lastUpdated:{text:'页面更新于'}
  }
})
