namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2678 = Foo of Foo2677 | Bar

[<RequireQualifiedAccess>]
module Foo2678 =
    let foo: Foo2678 = Foo2678.Foo Foo2677.foo
