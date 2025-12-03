namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9723 = Foo of Foo9722 | Bar

[<RequireQualifiedAccess>]
module Foo9723 =
    let foo: Foo9723 = Foo9723.Foo Foo9722.foo
