namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo10000 = Foo of Foo9999 | Bar

[<RequireQualifiedAccess>]
module Foo10000 =
    let foo: Foo10000 = Foo10000.Foo Foo9999.foo
