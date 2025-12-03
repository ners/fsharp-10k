namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9511 = Foo of Foo9510 | Bar

[<RequireQualifiedAccess>]
module Foo9511 =
    let foo: Foo9511 = Foo9511.Foo Foo9510.foo
