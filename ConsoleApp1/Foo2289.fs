namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2289 = Foo of Foo2288 | Bar

[<RequireQualifiedAccess>]
module Foo2289 =
    let foo: Foo2289 = Foo2289.Foo Foo2288.foo
