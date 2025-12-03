namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1817 = Foo of Foo1816 | Bar

[<RequireQualifiedAccess>]
module Foo1817 =
    let foo: Foo1817 = Foo1817.Foo Foo1816.foo
