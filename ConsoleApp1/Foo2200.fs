namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2200 = Foo of Foo2199 | Bar

[<RequireQualifiedAccess>]
module Foo2200 =
    let foo: Foo2200 = Foo2200.Foo Foo2199.foo
