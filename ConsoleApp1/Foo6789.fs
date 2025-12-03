namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6789 = Foo of Foo6788 | Bar

[<RequireQualifiedAccess>]
module Foo6789 =
    let foo: Foo6789 = Foo6789.Foo Foo6788.foo
