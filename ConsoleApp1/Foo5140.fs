namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5140 = Foo of Foo5139 | Bar

[<RequireQualifiedAccess>]
module Foo5140 =
    let foo: Foo5140 = Foo5140.Foo Foo5139.foo
