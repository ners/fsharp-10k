namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6432 = Foo of Foo6431 | Bar

[<RequireQualifiedAccess>]
module Foo6432 =
    let foo: Foo6432 = Foo6432.Foo Foo6431.foo
