namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1488 = Foo of Foo1487 | Bar

[<RequireQualifiedAccess>]
module Foo1488 =
    let foo: Foo1488 = Foo1488.Foo Foo1487.foo
