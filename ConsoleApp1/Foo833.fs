namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo833 = Foo of Foo832 | Bar

[<RequireQualifiedAccess>]
module Foo833 =
    let foo: Foo833 = Foo833.Foo Foo832.foo
