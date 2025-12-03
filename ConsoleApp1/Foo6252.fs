namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6252 = Foo of Foo6251 | Bar

[<RequireQualifiedAccess>]
module Foo6252 =
    let foo: Foo6252 = Foo6252.Foo Foo6251.foo
