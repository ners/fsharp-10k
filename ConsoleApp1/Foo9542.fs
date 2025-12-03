namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9542 = Foo of Foo9541 | Bar

[<RequireQualifiedAccess>]
module Foo9542 =
    let foo: Foo9542 = Foo9542.Foo Foo9541.foo
