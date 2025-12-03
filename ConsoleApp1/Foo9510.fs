namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9510 = Foo of Foo9509 | Bar

[<RequireQualifiedAccess>]
module Foo9510 =
    let foo: Foo9510 = Foo9510.Foo Foo9509.foo
