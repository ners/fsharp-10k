namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2151 = Foo of Foo2150 | Bar

[<RequireQualifiedAccess>]
module Foo2151 =
    let foo: Foo2151 = Foo2151.Foo Foo2150.foo
