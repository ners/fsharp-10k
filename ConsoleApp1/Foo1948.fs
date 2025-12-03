namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1948 = Foo of Foo1947 | Bar

[<RequireQualifiedAccess>]
module Foo1948 =
    let foo: Foo1948 = Foo1948.Foo Foo1947.foo
