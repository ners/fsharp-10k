namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9002 = Foo of Foo9001 | Bar

[<RequireQualifiedAccess>]
module Foo9002 =
    let foo: Foo9002 = Foo9002.Foo Foo9001.foo
