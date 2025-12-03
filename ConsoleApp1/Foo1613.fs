namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1613 = Foo of Foo1612 | Bar

[<RequireQualifiedAccess>]
module Foo1613 =
    let foo: Foo1613 = Foo1613.Foo Foo1612.foo
