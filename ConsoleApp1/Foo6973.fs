namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6973 = Foo of Foo6972 | Bar

[<RequireQualifiedAccess>]
module Foo6973 =
    let foo: Foo6973 = Foo6973.Foo Foo6972.foo
