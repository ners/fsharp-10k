namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1590 = Foo of Foo1589 | Bar

[<RequireQualifiedAccess>]
module Foo1590 =
    let foo: Foo1590 = Foo1590.Foo Foo1589.foo
