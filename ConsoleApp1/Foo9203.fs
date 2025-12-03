namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9203 = Foo of Foo9202 | Bar

[<RequireQualifiedAccess>]
module Foo9203 =
    let foo: Foo9203 = Foo9203.Foo Foo9202.foo
