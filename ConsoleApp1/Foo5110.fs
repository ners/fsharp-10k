namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5110 = Foo of Foo5109 | Bar

[<RequireQualifiedAccess>]
module Foo5110 =
    let foo: Foo5110 = Foo5110.Foo Foo5109.foo
