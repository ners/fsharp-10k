namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5256 = Foo of Foo5255 | Bar

[<RequireQualifiedAccess>]
module Foo5256 =
    let foo: Foo5256 = Foo5256.Foo Foo5255.foo
