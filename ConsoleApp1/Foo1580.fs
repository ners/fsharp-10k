namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1580 = Foo of Foo1579 | Bar

[<RequireQualifiedAccess>]
module Foo1580 =
    let foo: Foo1580 = Foo1580.Foo Foo1579.foo
