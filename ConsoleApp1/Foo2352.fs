namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2352 = Foo of Foo2351 | Bar

[<RequireQualifiedAccess>]
module Foo2352 =
    let foo: Foo2352 = Foo2352.Foo Foo2351.foo
