namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1165 = Foo of Foo1164 | Bar

[<RequireQualifiedAccess>]
module Foo1165 =
    let foo: Foo1165 = Foo1165.Foo Foo1164.foo
