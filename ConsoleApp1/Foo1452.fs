namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1452 = Foo of Foo1451 | Bar

[<RequireQualifiedAccess>]
module Foo1452 =
    let foo: Foo1452 = Foo1452.Foo Foo1451.foo
