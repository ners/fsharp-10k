namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2501 = Foo of Foo2500 | Bar

[<RequireQualifiedAccess>]
module Foo2501 =
    let foo: Foo2501 = Foo2501.Foo Foo2500.foo
