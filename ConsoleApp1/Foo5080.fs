namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5080 = Foo of Foo5079 | Bar

[<RequireQualifiedAccess>]
module Foo5080 =
    let foo: Foo5080 = Foo5080.Foo Foo5079.foo
