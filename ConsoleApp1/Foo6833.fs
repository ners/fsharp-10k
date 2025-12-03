namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6833 = Foo of Foo6832 | Bar

[<RequireQualifiedAccess>]
module Foo6833 =
    let foo: Foo6833 = Foo6833.Foo Foo6832.foo
