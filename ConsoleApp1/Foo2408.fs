namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2408 = Foo of Foo2407 | Bar

[<RequireQualifiedAccess>]
module Foo2408 =
    let foo: Foo2408 = Foo2408.Foo Foo2407.foo
