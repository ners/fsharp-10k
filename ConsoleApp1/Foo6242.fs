namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6242 = Foo of Foo6241 | Bar

[<RequireQualifiedAccess>]
module Foo6242 =
    let foo: Foo6242 = Foo6242.Foo Foo6241.foo
