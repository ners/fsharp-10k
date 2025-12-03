namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9388 = Foo of Foo9387 | Bar

[<RequireQualifiedAccess>]
module Foo9388 =
    let foo: Foo9388 = Foo9388.Foo Foo9387.foo
