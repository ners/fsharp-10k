namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9826 = Foo of Foo9825 | Bar

[<RequireQualifiedAccess>]
module Foo9826 =
    let foo: Foo9826 = Foo9826.Foo Foo9825.foo
