namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9222 = Foo of Foo9221 | Bar

[<RequireQualifiedAccess>]
module Foo9222 =
    let foo: Foo9222 = Foo9222.Foo Foo9221.foo
