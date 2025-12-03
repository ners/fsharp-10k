namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9221 = Foo of Foo9220 | Bar

[<RequireQualifiedAccess>]
module Foo9221 =
    let foo: Foo9221 = Foo9221.Foo Foo9220.foo
