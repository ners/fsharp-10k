namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6872 = Foo of Foo6871 | Bar

[<RequireQualifiedAccess>]
module Foo6872 =
    let foo: Foo6872 = Foo6872.Foo Foo6871.foo
