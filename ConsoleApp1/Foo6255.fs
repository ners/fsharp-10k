namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6255 = Foo of Foo6254 | Bar

[<RequireQualifiedAccess>]
module Foo6255 =
    let foo: Foo6255 = Foo6255.Foo Foo6254.foo
