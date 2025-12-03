namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6731 = Foo of Foo6730 | Bar

[<RequireQualifiedAccess>]
module Foo6731 =
    let foo: Foo6731 = Foo6731.Foo Foo6730.foo
