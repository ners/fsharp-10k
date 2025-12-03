namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5469 = Foo of Foo5468 | Bar

[<RequireQualifiedAccess>]
module Foo5469 =
    let foo: Foo5469 = Foo5469.Foo Foo5468.foo
