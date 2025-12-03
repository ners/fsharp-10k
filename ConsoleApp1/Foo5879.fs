namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5879 = Foo of Foo5878 | Bar

[<RequireQualifiedAccess>]
module Foo5879 =
    let foo: Foo5879 = Foo5879.Foo Foo5878.foo
