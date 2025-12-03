namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5526 = Foo of Foo5525 | Bar

[<RequireQualifiedAccess>]
module Foo5526 =
    let foo: Foo5526 = Foo5526.Foo Foo5525.foo
