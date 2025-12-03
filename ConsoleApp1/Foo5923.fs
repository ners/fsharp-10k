namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5923 = Foo of Foo5922 | Bar

[<RequireQualifiedAccess>]
module Foo5923 =
    let foo: Foo5923 = Foo5923.Foo Foo5922.foo
