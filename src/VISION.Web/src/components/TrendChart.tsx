import { useState } from 'react'
import type { TrendLine } from '../types/drive'
import { useLanguage } from '../i18n/useLanguage'

interface TrendChartProps {
  lines: TrendLine[]
  unit: string
  label: string
}

const width = 820
const height = 270
const inset = { top: 16, right: 14, bottom: 34, left: 62 }
const plotWidth = width - inset.left - inset.right
const plotHeight = height - inset.top - inset.bottom

function sampleWeek(values: number[]) {
  return Array.from({ length: 7 }, (_, index) => {
    const sourceIndex = Math.round((index / 6) * (values.length - 1))
    return values[sourceIndex]
  })
}

export function TrendChart({ lines, unit, label }: TrendChartProps) {
  const { t, locale } = useLanguage()
  const [period, setPeriod] = useState<'day' | 'week'>('day')
  const formatter = new Intl.NumberFormat(locale === 'fa' ? 'fa-IR' : 'en-US', { maximumFractionDigits: 0 })
  const hourFormatter = new Intl.NumberFormat(locale === 'fa' ? 'fa-IR' : 'en-US', { minimumIntegerDigits: 2, maximumFractionDigits: 0 })
  const chartLines = lines.map((line) => ({
    ...line,
    values: period === 'day' ? line.values : sampleWeek(line.values),
  }))
  const highestValue = Math.max(1, ...chartLines.flatMap((line) => line.values))
  const maxValue = Math.ceil(highestValue / 500) * 500
  const yTicks = Array.from({ length: 5 }, (_, index) => Math.round((maxValue / 4) * index))
  const timeLabels = period === 'day'
    ? ['00:00', '04:00', '08:00', '12:00', '16:00', '20:00', '24:00']
    : Array.from({ length: 7 }, (_, index) =>
      new Intl.DateTimeFormat(locale === 'fa' ? 'fa-IR' : 'en-US', { weekday: 'short' }).format(new Date(2026, 10, 23 + index)),
    )
  const xLabel = (labelValue: string) => period === 'day'
    ? labelValue.split(':').map((part) => hourFormatter.format(Number(part))).join(':')
    : labelValue

  return (
    <div className="trend-chart-content">
      <div className="trend-toolbar">
        <div className="trend-legend">
          {lines.map((line) => (
            <span className="trend-legend-item" key={line.id}>
              <span style={{ backgroundColor: line.color }} />
              {line.label}
            </span>
          ))}
        </div>
        <div className="segmented-control" role="group" aria-label={t('performanceTrend')}>
          <button type="button" className={period === 'day' ? 'segment is-selected' : 'segment'} aria-pressed={period === 'day'} onClick={() => setPeriod('day')}>
            {t('last24Hours')}
          </button>
          <button type="button" className={period === 'week' ? 'segment is-selected' : 'segment'} aria-pressed={period === 'week'} onClick={() => setPeriod('week')}>
            {t('last7Days')}
          </button>
        </div>
      </div>
      <div className="chart-wrap" role="img" aria-label={label}>
        <svg className="trend-chart" viewBox={`0 0 ${width} ${height}`} preserveAspectRatio="none">
          {yTicks.map((tick) => {
            const y = inset.top + plotHeight - (tick / maxValue) * plotHeight
            return (
              <g key={tick}>
                <line x1={inset.left} y1={y} x2={width - inset.right} y2={y} className="chart-grid-line" />
                <text x={inset.left - 10} y={y + 4} textAnchor="end" className="chart-axis-label">{formatter.format(tick)}</text>
              </g>
            )
          })}
          {chartLines.map((line) => {
            const points = line.values.map((value, index) => ({
              x: inset.left + (index / (line.values.length - 1)) * plotWidth,
              y: inset.top + plotHeight - (value / maxValue) * plotHeight,
              value,
            }))
            const path = points.map((point, index) => `${index === 0 ? 'M' : 'L'} ${point.x} ${point.y}`).join(' ')
            return (
              <g key={line.id}>
                <path d={path} className="chart-line" style={{ stroke: line.color }} />
                {points.filter((_, index) => index % 4 === 0 || index === points.length - 1).map((point) => (
                  <circle key={`${point.x}-${point.y}`} cx={point.x} cy={point.y} r="3.5" className="chart-point" style={{ stroke: line.color }}>
                    <title>{line.label}: {formatter.format(point.value)} {unit}</title>
                  </circle>
                ))}
              </g>
            )
          })}
          {timeLabels.map((time, index) => {
            const x = inset.left + (index / (timeLabels.length - 1)) * plotWidth
            return <text key={time} x={x} y={height - 5} textAnchor="middle" className="chart-axis-label">{xLabel(time)}</text>
          })}
        </svg>
      </div>
      <div className="chart-unit">{unit}</div>
    </div>
  )
}
