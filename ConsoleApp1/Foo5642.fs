namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5642 = Foo of Foo5641 | Bar

[<RequireQualifiedAccess>]
module Foo5642 =
    let foo: Foo5642 = Foo5642.Foo Foo5641.foo
