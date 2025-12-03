namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo803 = Foo of Foo802 | Bar

[<RequireQualifiedAccess>]
module Foo803 =
    let foo: Foo803 = Foo803.Foo Foo802.foo
