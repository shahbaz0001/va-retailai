import { useCallback } from 'react'

function getFocusable(root: HTMLElement) {
  const selector =
    'input,select,textarea,button,[tabindex]:not([tabindex="-1"])'
  const nodes = Array.from(root.querySelectorAll<HTMLElement>(selector))
  return nodes.filter((el) => !el.hasAttribute('disabled') && el.tabIndex !== -1 && el.offsetParent !== null)
}

export function useEnterAsTab() {
  return useCallback((e: React.KeyboardEvent) => {
    if (e.key !== 'Enter') return
    const target = e.target as HTMLElement | null
    if (!target) return

    // Allow native behavior in multiline textareas
    if (target.tagName.toLowerCase() === 'textarea') return

    const form = target.closest('form') as HTMLElement | null
    const root = form ?? (document.body as HTMLElement)
    const focusable = getFocusable(root)

    const idx = focusable.indexOf(target)
    if (idx === -1) return

    // If last focusable element, let form submit
    if (idx >= focusable.length - 1) return

    e.preventDefault()
    focusable[idx + 1]?.focus()
  }, [])
}

