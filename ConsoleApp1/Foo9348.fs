namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9348 = Foo of Foo9347 | Bar

[<RequireQualifiedAccess>]
module Foo9348 =
    let foo: Foo9348 = Foo9348.Foo Foo9347.foo
