namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9429 = Foo of Foo9428 | Bar

[<RequireQualifiedAccess>]
module Foo9429 =
    let foo: Foo9429 = Foo9429.Foo Foo9428.foo
