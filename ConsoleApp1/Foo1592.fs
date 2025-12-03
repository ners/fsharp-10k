namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1592 = Foo of Foo1591 | Bar

[<RequireQualifiedAccess>]
module Foo1592 =
    let foo: Foo1592 = Foo1592.Foo Foo1591.foo
