namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5344 = Foo of Foo5343 | Bar

[<RequireQualifiedAccess>]
module Foo5344 =
    let foo: Foo5344 = Foo5344.Foo Foo5343.foo
