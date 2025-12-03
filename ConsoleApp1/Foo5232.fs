namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5232 = Foo of Foo5231 | Bar

[<RequireQualifiedAccess>]
module Foo5232 =
    let foo: Foo5232 = Foo5232.Foo Foo5231.foo
