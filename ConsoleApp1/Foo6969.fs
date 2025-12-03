namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6969 = Foo of Foo6968 | Bar

[<RequireQualifiedAccess>]
module Foo6969 =
    let foo: Foo6969 = Foo6969.Foo Foo6968.foo
