namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1518 = Foo of Foo1517 | Bar

[<RequireQualifiedAccess>]
module Foo1518 =
    let foo: Foo1518 = Foo1518.Foo Foo1517.foo
