namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1520 = Foo of Foo1519 | Bar

[<RequireQualifiedAccess>]
module Foo1520 =
    let foo: Foo1520 = Foo1520.Foo Foo1519.foo
