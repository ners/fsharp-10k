namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9537 = Foo of Foo9536 | Bar

[<RequireQualifiedAccess>]
module Foo9537 =
    let foo: Foo9537 = Foo9537.Foo Foo9536.foo
