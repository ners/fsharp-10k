namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5305 = Foo of Foo5304 | Bar

[<RequireQualifiedAccess>]
module Foo5305 =
    let foo: Foo5305 = Foo5305.Foo Foo5304.foo
