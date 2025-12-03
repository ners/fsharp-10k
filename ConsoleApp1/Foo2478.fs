namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2478 = Foo of Foo2477 | Bar

[<RequireQualifiedAccess>]
module Foo2478 =
    let foo: Foo2478 = Foo2478.Foo Foo2477.foo
