namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6125 = Foo of Foo6124 | Bar

[<RequireQualifiedAccess>]
module Foo6125 =
    let foo: Foo6125 = Foo6125.Foo Foo6124.foo
