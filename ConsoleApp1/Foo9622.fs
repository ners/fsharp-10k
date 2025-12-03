namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9622 = Foo of Foo9621 | Bar

[<RequireQualifiedAccess>]
module Foo9622 =
    let foo: Foo9622 = Foo9622.Foo Foo9621.foo
