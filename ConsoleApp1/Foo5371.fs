namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5371 = Foo of Foo5370 | Bar

[<RequireQualifiedAccess>]
module Foo5371 =
    let foo: Foo5371 = Foo5371.Foo Foo5370.foo
