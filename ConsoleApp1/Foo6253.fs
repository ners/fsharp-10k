namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6253 = Foo of Foo6252 | Bar

[<RequireQualifiedAccess>]
module Foo6253 =
    let foo: Foo6253 = Foo6253.Foo Foo6252.foo
