namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4126 = Foo of Foo4125 | Bar

[<RequireQualifiedAccess>]
module Foo4126 =
    let foo: Foo4126 = Foo4126.Foo Foo4125.foo
