namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo328 = Foo of Foo327 | Bar

[<RequireQualifiedAccess>]
module Foo328 =
    let foo: Foo328 = Foo328.Foo Foo327.foo
