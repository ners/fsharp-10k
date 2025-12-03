namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1487 = Foo of Foo1486 | Bar

[<RequireQualifiedAccess>]
module Foo1487 =
    let foo: Foo1487 = Foo1487.Foo Foo1486.foo
