namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9 = Foo of Foo8 | Bar

[<RequireQualifiedAccess>]
module Foo9 =
    let foo: Foo9 = Foo9.Foo Foo8.foo
