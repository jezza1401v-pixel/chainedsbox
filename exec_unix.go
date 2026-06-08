//go:build !windows

package main

import (
	"os"
	"syscall"
)

func execLlamaServer(bin string, args []string) error {
	return syscall.Exec(bin, args, os.Environ())
}
