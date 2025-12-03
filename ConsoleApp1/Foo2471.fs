namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2471 = Foo of Foo2470 | Bar

[<RequireQualifiedAccess>]
module Foo2471 =
    let foo: Foo2471 = Foo2471.Foo Foo2470.foo
