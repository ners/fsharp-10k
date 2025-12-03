namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo10 = Foo of Foo9 | Bar

[<RequireQualifiedAccess>]
module Foo10 =
    let foo: Foo10 = Foo10.Foo Foo9.foo
