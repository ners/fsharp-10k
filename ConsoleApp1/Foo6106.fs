namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6106 = Foo of Foo6105 | Bar

[<RequireQualifiedAccess>]
module Foo6106 =
    let foo: Foo6106 = Foo6106.Foo Foo6105.foo
