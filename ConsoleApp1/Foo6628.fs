namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6628 = Foo of Foo6627 | Bar

[<RequireQualifiedAccess>]
module Foo6628 =
    let foo: Foo6628 = Foo6628.Foo Foo6627.foo
