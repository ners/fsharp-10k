namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9825 = Foo of Foo9824 | Bar

[<RequireQualifiedAccess>]
module Foo9825 =
    let foo: Foo9825 = Foo9825.Foo Foo9824.foo
