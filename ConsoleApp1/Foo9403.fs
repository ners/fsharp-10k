namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9403 = Foo of Foo9402 | Bar

[<RequireQualifiedAccess>]
module Foo9403 =
    let foo: Foo9403 = Foo9403.Foo Foo9402.foo
