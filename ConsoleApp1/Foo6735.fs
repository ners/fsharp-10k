namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6735 = Foo of Foo6734 | Bar

[<RequireQualifiedAccess>]
module Foo6735 =
    let foo: Foo6735 = Foo6735.Foo Foo6734.foo
