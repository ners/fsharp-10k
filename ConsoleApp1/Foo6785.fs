namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6785 = Foo of Foo6784 | Bar

[<RequireQualifiedAccess>]
module Foo6785 =
    let foo: Foo6785 = Foo6785.Foo Foo6784.foo
