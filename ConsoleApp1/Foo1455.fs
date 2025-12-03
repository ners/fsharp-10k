namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1455 = Foo of Foo1454 | Bar

[<RequireQualifiedAccess>]
module Foo1455 =
    let foo: Foo1455 = Foo1455.Foo Foo1454.foo
