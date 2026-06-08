//go:build windows

package main

import (
	"os"
	"os/exec"
)

func execLlamaServer(bin string, args []string) error {
	cmd := exec.Command(bin, args[1:]...)
	cmd.Stdout = os.Stdout
	cmd.Stderr = os.Stderr
	cmd.Stdin = os.Stdin
	return cmd.Run()
}
