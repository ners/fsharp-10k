namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6105 = Foo of Foo6104 | Bar

[<RequireQualifiedAccess>]
module Foo6105 =
    let foo: Foo6105 = Foo6105.Foo Foo6104.foo
