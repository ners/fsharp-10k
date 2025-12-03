namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5139 = Foo of Foo5138 | Bar

[<RequireQualifiedAccess>]
module Foo5139 =
    let foo: Foo5139 = Foo5139.Foo Foo5138.foo
