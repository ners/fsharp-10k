namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9202 = Foo of Foo9201 | Bar

[<RequireQualifiedAccess>]
module Foo9202 =
    let foo: Foo9202 = Foo9202.Foo Foo9201.foo
