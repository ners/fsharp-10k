namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6206 = Foo of Foo6205 | Bar

[<RequireQualifiedAccess>]
module Foo6206 =
    let foo: Foo6206 = Foo6206.Foo Foo6205.foo
