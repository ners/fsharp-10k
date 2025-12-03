namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6705 = Foo of Foo6704 | Bar

[<RequireQualifiedAccess>]
module Foo6705 =
    let foo: Foo6705 = Foo6705.Foo Foo6704.foo
