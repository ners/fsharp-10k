namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9603 = Foo of Foo9602 | Bar

[<RequireQualifiedAccess>]
module Foo9603 =
    let foo: Foo9603 = Foo9603.Foo Foo9602.foo
