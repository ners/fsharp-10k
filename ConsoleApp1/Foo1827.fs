namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1827 = Foo of Foo1826 | Bar

[<RequireQualifiedAccess>]
module Foo1827 =
    let foo: Foo1827 = Foo1827.Foo Foo1826.foo
