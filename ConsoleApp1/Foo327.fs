namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo327 = Foo of Foo326 | Bar

[<RequireQualifiedAccess>]
module Foo327 =
    let foo: Foo327 = Foo327.Foo Foo326.foo
