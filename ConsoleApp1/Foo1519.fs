namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1519 = Foo of Foo1518 | Bar

[<RequireQualifiedAccess>]
module Foo1519 =
    let foo: Foo1519 = Foo1519.Foo Foo1518.foo
