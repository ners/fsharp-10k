namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5649 = Foo of Foo5648 | Bar

[<RequireQualifiedAccess>]
module Foo5649 =
    let foo: Foo5649 = Foo5649.Foo Foo5648.foo
