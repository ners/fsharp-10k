namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo500 = Foo of Foo499 | Bar

[<RequireQualifiedAccess>]
module Foo500 =
    let foo: Foo500 = Foo500.Foo Foo499.foo
