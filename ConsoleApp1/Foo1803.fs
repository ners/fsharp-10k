namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1803 = Foo of Foo1802 | Bar

[<RequireQualifiedAccess>]
module Foo1803 =
    let foo: Foo1803 = Foo1803.Foo Foo1802.foo
