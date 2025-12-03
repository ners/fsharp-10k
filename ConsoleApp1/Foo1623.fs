namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1623 = Foo of Foo1622 | Bar

[<RequireQualifiedAccess>]
module Foo1623 =
    let foo: Foo1623 = Foo1623.Foo Foo1622.foo
