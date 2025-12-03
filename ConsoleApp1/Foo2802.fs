namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2802 = Foo of Foo2801 | Bar

[<RequireQualifiedAccess>]
module Foo2802 =
    let foo: Foo2802 = Foo2802.Foo Foo2801.foo
