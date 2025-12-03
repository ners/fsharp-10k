namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1480 = Foo of Foo1479 | Bar

[<RequireQualifiedAccess>]
module Foo1480 =
    let foo: Foo1480 = Foo1480.Foo Foo1479.foo
