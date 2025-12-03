namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6042 = Foo of Foo6041 | Bar

[<RequireQualifiedAccess>]
module Foo6042 =
    let foo: Foo6042 = Foo6042.Foo Foo6041.foo
