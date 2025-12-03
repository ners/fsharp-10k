namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5793 = Foo of Foo5792 | Bar

[<RequireQualifiedAccess>]
module Foo5793 =
    let foo: Foo5793 = Foo5793.Foo Foo5792.foo
