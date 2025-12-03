namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9785 = Foo of Foo9784 | Bar

[<RequireQualifiedAccess>]
module Foo9785 =
    let foo: Foo9785 = Foo9785.Foo Foo9784.foo
