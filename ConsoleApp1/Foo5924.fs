namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5924 = Foo of Foo5923 | Bar

[<RequireQualifiedAccess>]
module Foo5924 =
    let foo: Foo5924 = Foo5924.Foo Foo5923.foo
