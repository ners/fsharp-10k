namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9608 = Foo of Foo9607 | Bar

[<RequireQualifiedAccess>]
module Foo9608 =
    let foo: Foo9608 = Foo9608.Foo Foo9607.foo
