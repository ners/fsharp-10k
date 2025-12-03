namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2445 = Foo of Foo2444 | Bar

[<RequireQualifiedAccess>]
module Foo2445 =
    let foo: Foo2445 = Foo2445.Foo Foo2444.foo
