namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5922 = Foo of Foo5921 | Bar

[<RequireQualifiedAccess>]
module Foo5922 =
    let foo: Foo5922 = Foo5922.Foo Foo5921.foo
