namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6031 = Foo of Foo6030 | Bar

[<RequireQualifiedAccess>]
module Foo6031 =
    let foo: Foo6031 = Foo6031.Foo Foo6030.foo
