namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5974 = Foo of Foo5973 | Bar

[<RequireQualifiedAccess>]
module Foo5974 =
    let foo: Foo5974 = Foo5974.Foo Foo5973.foo
