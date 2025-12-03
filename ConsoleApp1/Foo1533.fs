namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1533 = Foo of Foo1532 | Bar

[<RequireQualifiedAccess>]
module Foo1533 =
    let foo: Foo1533 = Foo1533.Foo Foo1532.foo
