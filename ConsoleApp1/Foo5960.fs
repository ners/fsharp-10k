namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5960 = Foo of Foo5959 | Bar

[<RequireQualifiedAccess>]
module Foo5960 =
    let foo: Foo5960 = Foo5960.Foo Foo5959.foo
