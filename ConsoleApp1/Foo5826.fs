namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5826 = Foo of Foo5825 | Bar

[<RequireQualifiedAccess>]
module Foo5826 =
    let foo: Foo5826 = Foo5826.Foo Foo5825.foo
