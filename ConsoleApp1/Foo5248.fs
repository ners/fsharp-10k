namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5248 = Foo of Foo5247 | Bar

[<RequireQualifiedAccess>]
module Foo5248 =
    let foo: Foo5248 = Foo5248.Foo Foo5247.foo
