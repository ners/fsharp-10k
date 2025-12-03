namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1430 = Foo of Foo1429 | Bar

[<RequireQualifiedAccess>]
module Foo1430 =
    let foo: Foo1430 = Foo1430.Foo Foo1429.foo
