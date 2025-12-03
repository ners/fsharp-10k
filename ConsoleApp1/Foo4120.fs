namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4120 = Foo of Foo4119 | Bar

[<RequireQualifiedAccess>]
module Foo4120 =
    let foo: Foo4120 = Foo4120.Foo Foo4119.foo
