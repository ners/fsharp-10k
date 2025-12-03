namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5410 = Foo of Foo5409 | Bar

[<RequireQualifiedAccess>]
module Foo5410 =
    let foo: Foo5410 = Foo5410.Foo Foo5409.foo
