namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5485 = Foo of Foo5484 | Bar

[<RequireQualifiedAccess>]
module Foo5485 =
    let foo: Foo5485 = Foo5485.Foo Foo5484.foo
