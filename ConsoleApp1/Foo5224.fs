namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5224 = Foo of Foo5223 | Bar

[<RequireQualifiedAccess>]
module Foo5224 =
    let foo: Foo5224 = Foo5224.Foo Foo5223.foo
