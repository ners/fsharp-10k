namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1485 = Foo of Foo1484 | Bar

[<RequireQualifiedAccess>]
module Foo1485 =
    let foo: Foo1485 = Foo1485.Foo Foo1484.foo
