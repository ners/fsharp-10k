namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6863 = Foo of Foo6862 | Bar

[<RequireQualifiedAccess>]
module Foo6863 =
    let foo: Foo6863 = Foo6863.Foo Foo6862.foo
