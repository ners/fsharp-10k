namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9106 = Foo of Foo9105 | Bar

[<RequireQualifiedAccess>]
module Foo9106 =
    let foo: Foo9106 = Foo9106.Foo Foo9105.foo
