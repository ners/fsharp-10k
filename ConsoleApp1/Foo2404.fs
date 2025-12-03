namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2404 = Foo of Foo2403 | Bar

[<RequireQualifiedAccess>]
module Foo2404 =
    let foo: Foo2404 = Foo2404.Foo Foo2403.foo
