namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6437 = Foo of Foo6436 | Bar

[<RequireQualifiedAccess>]
module Foo6437 =
    let foo: Foo6437 = Foo6437.Foo Foo6436.foo
