namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6248 = Foo of Foo6247 | Bar

[<RequireQualifiedAccess>]
module Foo6248 =
    let foo: Foo6248 = Foo6248.Foo Foo6247.foo
