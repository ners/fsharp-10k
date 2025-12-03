namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9032 = Foo of Foo9031 | Bar

[<RequireQualifiedAccess>]
module Foo9032 =
    let foo: Foo9032 = Foo9032.Foo Foo9031.foo
