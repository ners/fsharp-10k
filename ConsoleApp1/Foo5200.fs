namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5200 = Foo of Foo5199 | Bar

[<RequireQualifiedAccess>]
module Foo5200 =
    let foo: Foo5200 = Foo5200.Foo Foo5199.foo
