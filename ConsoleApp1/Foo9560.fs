namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9560 = Foo of Foo9559 | Bar

[<RequireQualifiedAccess>]
module Foo9560 =
    let foo: Foo9560 = Foo9560.Foo Foo9559.foo
