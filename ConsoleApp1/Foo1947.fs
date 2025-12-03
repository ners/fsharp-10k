namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1947 = Foo of Foo1946 | Bar

[<RequireQualifiedAccess>]
module Foo1947 =
    let foo: Foo1947 = Foo1947.Foo Foo1946.foo
