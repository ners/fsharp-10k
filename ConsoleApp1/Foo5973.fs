namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5973 = Foo of Foo5972 | Bar

[<RequireQualifiedAccess>]
module Foo5973 =
    let foo: Foo5973 = Foo5973.Foo Foo5972.foo
