namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1500 = Foo of Foo1499 | Bar

[<RequireQualifiedAccess>]
module Foo1500 =
    let foo: Foo1500 = Foo1500.Foo Foo1499.foo
