namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9171 = Foo of Foo9170 | Bar

[<RequireQualifiedAccess>]
module Foo9171 =
    let foo: Foo9171 = Foo9171.Foo Foo9170.foo
