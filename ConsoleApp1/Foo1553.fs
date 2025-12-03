namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1553 = Foo of Foo1552 | Bar

[<RequireQualifiedAccess>]
module Foo1553 =
    let foo: Foo1553 = Foo1553.Foo Foo1552.foo
