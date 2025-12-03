namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6479 = Foo of Foo6478 | Bar

[<RequireQualifiedAccess>]
module Foo6479 =
    let foo: Foo6479 = Foo6479.Foo Foo6478.foo
