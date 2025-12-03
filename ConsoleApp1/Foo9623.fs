namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9623 = Foo of Foo9622 | Bar

[<RequireQualifiedAccess>]
module Foo9623 =
    let foo: Foo9623 = Foo9623.Foo Foo9622.foo
