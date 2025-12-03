namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6241 = Foo of Foo6240 | Bar

[<RequireQualifiedAccess>]
module Foo6241 =
    let foo: Foo6241 = Foo6241.Foo Foo6240.foo
