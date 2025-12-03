namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5665 = Foo of Foo5664 | Bar

[<RequireQualifiedAccess>]
module Foo5665 =
    let foo: Foo5665 = Foo5665.Foo Foo5664.foo
