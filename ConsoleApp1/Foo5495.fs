namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5495 = Foo of Foo5494 | Bar

[<RequireQualifiedAccess>]
module Foo5495 =
    let foo: Foo5495 = Foo5495.Foo Foo5494.foo
