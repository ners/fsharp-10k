namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9327 = Foo of Foo9326 | Bar

[<RequireQualifiedAccess>]
module Foo9327 =
    let foo: Foo9327 = Foo9327.Foo Foo9326.foo
