namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2321 = Foo of Foo2320 | Bar

[<RequireQualifiedAccess>]
module Foo2321 =
    let foo: Foo2321 = Foo2321.Foo Foo2320.foo
