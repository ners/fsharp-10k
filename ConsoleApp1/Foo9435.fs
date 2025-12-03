namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9435 = Foo of Foo9434 | Bar

[<RequireQualifiedAccess>]
module Foo9435 =
    let foo: Foo9435 = Foo9435.Foo Foo9434.foo
