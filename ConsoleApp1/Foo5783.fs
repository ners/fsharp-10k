namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5783 = Foo of Foo5782 | Bar

[<RequireQualifiedAccess>]
module Foo5783 =
    let foo: Foo5783 = Foo5783.Foo Foo5782.foo
