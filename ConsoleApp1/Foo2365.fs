namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2365 = Foo of Foo2364 | Bar

[<RequireQualifiedAccess>]
module Foo2365 =
    let foo: Foo2365 = Foo2365.Foo Foo2364.foo
