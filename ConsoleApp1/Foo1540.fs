namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1540 = Foo of Foo1539 | Bar

[<RequireQualifiedAccess>]
module Foo1540 =
    let foo: Foo1540 = Foo1540.Foo Foo1539.foo
