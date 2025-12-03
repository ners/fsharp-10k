namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1709 = Foo of Foo1708 | Bar

[<RequireQualifiedAccess>]
module Foo1709 =
    let foo: Foo1709 = Foo1709.Foo Foo1708.foo
