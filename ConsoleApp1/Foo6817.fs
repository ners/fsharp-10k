namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6817 = Foo of Foo6816 | Bar

[<RequireQualifiedAccess>]
module Foo6817 =
    let foo: Foo6817 = Foo6817.Foo Foo6816.foo
