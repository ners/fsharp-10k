namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9066 = Foo of Foo9065 | Bar

[<RequireQualifiedAccess>]
module Foo9066 =
    let foo: Foo9066 = Foo9066.Foo Foo9065.foo
