namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo501 = Foo of Foo500 | Bar

[<RequireQualifiedAccess>]
module Foo501 =
    let foo: Foo501 = Foo501.Foo Foo500.foo
