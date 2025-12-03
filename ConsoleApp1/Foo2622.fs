namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2622 = Foo of Foo2621 | Bar

[<RequireQualifiedAccess>]
module Foo2622 =
    let foo: Foo2622 = Foo2622.Foo Foo2621.foo
