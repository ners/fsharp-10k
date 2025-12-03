namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5630 = Foo of Foo5629 | Bar

[<RequireQualifiedAccess>]
module Foo5630 =
    let foo: Foo5630 = Foo5630.Foo Foo5629.foo
