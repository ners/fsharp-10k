namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6987 = Foo of Foo6986 | Bar

[<RequireQualifiedAccess>]
module Foo6987 =
    let foo: Foo6987 = Foo6987.Foo Foo6986.foo
