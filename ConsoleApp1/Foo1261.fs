namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1261 = Foo of Foo1260 | Bar

[<RequireQualifiedAccess>]
module Foo1261 =
    let foo: Foo1261 = Foo1261.Foo Foo1260.foo
