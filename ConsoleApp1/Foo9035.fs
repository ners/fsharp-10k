namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9035 = Foo of Foo9034 | Bar

[<RequireQualifiedAccess>]
module Foo9035 =
    let foo: Foo9035 = Foo9035.Foo Foo9034.foo
