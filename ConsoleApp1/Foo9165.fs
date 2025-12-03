namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9165 = Foo of Foo9164 | Bar

[<RequireQualifiedAccess>]
module Foo9165 =
    let foo: Foo9165 = Foo9165.Foo Foo9164.foo
