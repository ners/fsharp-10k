namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9204 = Foo of Foo9203 | Bar

[<RequireQualifiedAccess>]
module Foo9204 =
    let foo: Foo9204 = Foo9204.Foo Foo9203.foo
