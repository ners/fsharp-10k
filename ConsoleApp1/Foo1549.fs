namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1549 = Foo of Foo1548 | Bar

[<RequireQualifiedAccess>]
module Foo1549 =
    let foo: Foo1549 = Foo1549.Foo Foo1548.foo
