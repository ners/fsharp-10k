namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2405 = Foo of Foo2404 | Bar

[<RequireQualifiedAccess>]
module Foo2405 =
    let foo: Foo2405 = Foo2405.Foo Foo2404.foo
