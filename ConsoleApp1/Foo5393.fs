namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5393 = Foo of Foo5392 | Bar

[<RequireQualifiedAccess>]
module Foo5393 =
    let foo: Foo5393 = Foo5393.Foo Foo5392.foo
