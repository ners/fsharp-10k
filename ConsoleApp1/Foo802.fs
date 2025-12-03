namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo802 = Foo of Foo801 | Bar

[<RequireQualifiedAccess>]
module Foo802 =
    let foo: Foo802 = Foo802.Foo Foo801.foo
