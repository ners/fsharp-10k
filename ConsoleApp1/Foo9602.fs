namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9602 = Foo of Foo9601 | Bar

[<RequireQualifiedAccess>]
module Foo9602 =
    let foo: Foo9602 = Foo9602.Foo Foo9601.foo
