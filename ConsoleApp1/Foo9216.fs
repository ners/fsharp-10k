namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9216 = Foo of Foo9215 | Bar

[<RequireQualifiedAccess>]
module Foo9216 =
    let foo: Foo9216 = Foo9216.Foo Foo9215.foo
