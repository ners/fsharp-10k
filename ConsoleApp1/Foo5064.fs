namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5064 = Foo of Foo5063 | Bar

[<RequireQualifiedAccess>]
module Foo5064 =
    let foo: Foo5064 = Foo5064.Foo Foo5063.foo
