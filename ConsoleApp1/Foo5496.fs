namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5496 = Foo of Foo5495 | Bar

[<RequireQualifiedAccess>]
module Foo5496 =
    let foo: Foo5496 = Foo5496.Foo Foo5495.foo
