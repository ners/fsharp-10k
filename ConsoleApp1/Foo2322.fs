namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2322 = Foo of Foo2321 | Bar

[<RequireQualifiedAccess>]
module Foo2322 =
    let foo: Foo2322 = Foo2322.Foo Foo2321.foo
