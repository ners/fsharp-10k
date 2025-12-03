namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4803 = Foo of Foo4802 | Bar

[<RequireQualifiedAccess>]
module Foo4803 =
    let foo: Foo4803 = Foo4803.Foo Foo4802.foo
