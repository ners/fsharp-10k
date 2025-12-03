namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9215 = Foo of Foo9214 | Bar

[<RequireQualifiedAccess>]
module Foo9215 =
    let foo: Foo9215 = Foo9215.Foo Foo9214.foo
