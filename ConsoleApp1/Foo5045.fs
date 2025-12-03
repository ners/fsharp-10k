namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5045 = Foo of Foo5044 | Bar

[<RequireQualifiedAccess>]
module Foo5045 =
    let foo: Foo5045 = Foo5045.Foo Foo5044.foo
