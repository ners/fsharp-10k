namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5700 = Foo of Foo5699 | Bar

[<RequireQualifiedAccess>]
module Foo5700 =
    let foo: Foo5700 = Foo5700.Foo Foo5699.foo
