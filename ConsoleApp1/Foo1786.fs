namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1786 = Foo of Foo1785 | Bar

[<RequireQualifiedAccess>]
module Foo1786 =
    let foo: Foo1786 = Foo1786.Foo Foo1785.foo
