namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9332 = Foo of Foo9331 | Bar

[<RequireQualifiedAccess>]
module Foo9332 =
    let foo: Foo9332 = Foo9332.Foo Foo9331.foo
