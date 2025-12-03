namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4223 = Foo of Foo4222 | Bar

[<RequireQualifiedAccess>]
module Foo4223 =
    let foo: Foo4223 = Foo4223.Foo Foo4222.foo
