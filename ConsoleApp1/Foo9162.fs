namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9162 = Foo of Foo9161 | Bar

[<RequireQualifiedAccess>]
module Foo9162 =
    let foo: Foo9162 = Foo9162.Foo Foo9161.foo
