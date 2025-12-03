namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2446 = Foo of Foo2445 | Bar

[<RequireQualifiedAccess>]
module Foo2446 =
    let foo: Foo2446 = Foo2446.Foo Foo2445.foo
