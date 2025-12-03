namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1700 = Foo of Foo1699 | Bar

[<RequireQualifiedAccess>]
module Foo1700 =
    let foo: Foo1700 = Foo1700.Foo Foo1699.foo
