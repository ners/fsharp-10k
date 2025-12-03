namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5130 = Foo of Foo5129 | Bar

[<RequireQualifiedAccess>]
module Foo5130 =
    let foo: Foo5130 = Foo5130.Foo Foo5129.foo
