namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1481 = Foo of Foo1480 | Bar

[<RequireQualifiedAccess>]
module Foo1481 =
    let foo: Foo1481 = Foo1481.Foo Foo1480.foo
