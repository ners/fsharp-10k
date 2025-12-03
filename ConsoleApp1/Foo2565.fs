namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2565 = Foo of Foo2564 | Bar

[<RequireQualifiedAccess>]
module Foo2565 =
    let foo: Foo2565 = Foo2565.Foo Foo2564.foo
