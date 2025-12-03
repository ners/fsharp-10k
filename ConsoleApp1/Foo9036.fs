namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9036 = Foo of Foo9035 | Bar

[<RequireQualifiedAccess>]
module Foo9036 =
    let foo: Foo9036 = Foo9036.Foo Foo9035.foo
