namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2650 = Foo of Foo2649 | Bar

[<RequireQualifiedAccess>]
module Foo2650 =
    let foo: Foo2650 = Foo2650.Foo Foo2649.foo
