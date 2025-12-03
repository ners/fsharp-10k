namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6494 = Foo of Foo6493 | Bar

[<RequireQualifiedAccess>]
module Foo6494 =
    let foo: Foo6494 = Foo6494.Foo Foo6493.foo
