namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5971 = Foo of Foo5970 | Bar

[<RequireQualifiedAccess>]
module Foo5971 =
    let foo: Foo5971 = Foo5971.Foo Foo5970.foo
