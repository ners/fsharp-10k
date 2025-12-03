namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6627 = Foo of Foo6626 | Bar

[<RequireQualifiedAccess>]
module Foo6627 =
    let foo: Foo6627 = Foo6627.Foo Foo6626.foo
