namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9665 = Foo of Foo9664 | Bar

[<RequireQualifiedAccess>]
module Foo9665 =
    let foo: Foo9665 = Foo9665.Foo Foo9664.foo
