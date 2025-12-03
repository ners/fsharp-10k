namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9054 = Foo of Foo9053 | Bar

[<RequireQualifiedAccess>]
module Foo9054 =
    let foo: Foo9054 = Foo9054.Foo Foo9053.foo
