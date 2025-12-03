namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2472 = Foo of Foo2471 | Bar

[<RequireQualifiedAccess>]
module Foo2472 =
    let foo: Foo2472 = Foo2472.Foo Foo2471.foo
