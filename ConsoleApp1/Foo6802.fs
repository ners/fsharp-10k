namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6802 = Foo of Foo6801 | Bar

[<RequireQualifiedAccess>]
module Foo6802 =
    let foo: Foo6802 = Foo6802.Foo Foo6801.foo
