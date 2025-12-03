namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5508 = Foo of Foo5507 | Bar

[<RequireQualifiedAccess>]
module Foo5508 =
    let foo: Foo5508 = Foo5508.Foo Foo5507.foo
