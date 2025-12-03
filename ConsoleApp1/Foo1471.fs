namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1471 = Foo of Foo1470 | Bar

[<RequireQualifiedAccess>]
module Foo1471 =
    let foo: Foo1471 = Foo1471.Foo Foo1470.foo
