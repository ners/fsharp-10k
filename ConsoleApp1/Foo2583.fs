namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2583 = Foo of Foo2582 | Bar

[<RequireQualifiedAccess>]
module Foo2583 =
    let foo: Foo2583 = Foo2583.Foo Foo2582.foo
