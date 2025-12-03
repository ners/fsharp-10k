namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9153 = Foo of Foo9152 | Bar

[<RequireQualifiedAccess>]
module Foo9153 =
    let foo: Foo9153 = Foo9153.Foo Foo9152.foo
