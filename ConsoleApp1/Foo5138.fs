namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5138 = Foo of Foo5137 | Bar

[<RequireQualifiedAccess>]
module Foo5138 =
    let foo: Foo5138 = Foo5138.Foo Foo5137.foo
