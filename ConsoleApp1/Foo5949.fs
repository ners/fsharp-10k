namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5949 = Foo of Foo5948 | Bar

[<RequireQualifiedAccess>]
module Foo5949 =
    let foo: Foo5949 = Foo5949.Foo Foo5948.foo
