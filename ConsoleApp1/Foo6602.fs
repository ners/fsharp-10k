namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6602 = Foo of Foo6601 | Bar

[<RequireQualifiedAccess>]
module Foo6602 =
    let foo: Foo6602 = Foo6602.Foo Foo6601.foo
