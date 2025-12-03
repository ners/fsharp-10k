namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5063 = Foo of Foo5062 | Bar

[<RequireQualifiedAccess>]
module Foo5063 =
    let foo: Foo5063 = Foo5063.Foo Foo5062.foo
