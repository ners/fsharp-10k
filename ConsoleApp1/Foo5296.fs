namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5296 = Foo of Foo5295 | Bar

[<RequireQualifiedAccess>]
module Foo5296 =
    let foo: Foo5296 = Foo5296.Foo Foo5295.foo
