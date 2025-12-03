namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1498 = Foo of Foo1497 | Bar

[<RequireQualifiedAccess>]
module Foo1498 =
    let foo: Foo1498 = Foo1498.Foo Foo1497.foo
