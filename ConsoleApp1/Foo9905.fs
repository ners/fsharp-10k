namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9905 = Foo of Foo9904 | Bar

[<RequireQualifiedAccess>]
module Foo9905 =
    let foo: Foo9905 = Foo9905.Foo Foo9904.foo
