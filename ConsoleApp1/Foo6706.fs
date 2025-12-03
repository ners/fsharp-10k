namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6706 = Foo of Foo6705 | Bar

[<RequireQualifiedAccess>]
module Foo6706 =
    let foo: Foo6706 = Foo6706.Foo Foo6705.foo
