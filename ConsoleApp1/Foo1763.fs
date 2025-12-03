namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1763 = Foo of Foo1762 | Bar

[<RequireQualifiedAccess>]
module Foo1763 =
    let foo: Foo1763 = Foo1763.Foo Foo1762.foo
