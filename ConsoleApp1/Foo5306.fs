namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5306 = Foo of Foo5305 | Bar

[<RequireQualifiedAccess>]
module Foo5306 =
    let foo: Foo5306 = Foo5306.Foo Foo5305.foo
