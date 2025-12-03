namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6146 = Foo of Foo6145 | Bar

[<RequireQualifiedAccess>]
module Foo6146 =
    let foo: Foo6146 = Foo6146.Foo Foo6145.foo
