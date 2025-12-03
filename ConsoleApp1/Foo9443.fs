namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9443 = Foo of Foo9442 | Bar

[<RequireQualifiedAccess>]
module Foo9443 =
    let foo: Foo9443 = Foo9443.Foo Foo9442.foo
