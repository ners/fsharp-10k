namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5921 = Foo of Foo5920 | Bar

[<RequireQualifiedAccess>]
module Foo5921 =
    let foo: Foo5921 = Foo5921.Foo Foo5920.foo
