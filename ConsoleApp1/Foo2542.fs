namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2542 = Foo of Foo2541 | Bar

[<RequireQualifiedAccess>]
module Foo2542 =
    let foo: Foo2542 = Foo2542.Foo Foo2541.foo
