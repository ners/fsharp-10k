namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1529 = Foo of Foo1528 | Bar

[<RequireQualifiedAccess>]
module Foo1529 =
    let foo: Foo1529 = Foo1529.Foo Foo1528.foo
