namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6378 = Foo of Foo6377 | Bar

[<RequireQualifiedAccess>]
module Foo6378 =
    let foo: Foo6378 = Foo6378.Foo Foo6377.foo
