namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6377 = Foo of Foo6376 | Bar

[<RequireQualifiedAccess>]
module Foo6377 =
    let foo: Foo6377 = Foo6377.Foo Foo6376.foo
