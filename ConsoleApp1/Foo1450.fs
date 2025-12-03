namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1450 = Foo of Foo1449 | Bar

[<RequireQualifiedAccess>]
module Foo1450 =
    let foo: Foo1450 = Foo1450.Foo Foo1449.foo
