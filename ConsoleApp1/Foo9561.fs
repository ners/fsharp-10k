namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9561 = Foo of Foo9560 | Bar

[<RequireQualifiedAccess>]
module Foo9561 =
    let foo: Foo9561 = Foo9561.Foo Foo9560.foo
