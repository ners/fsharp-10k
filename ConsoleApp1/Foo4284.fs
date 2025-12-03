namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4284 = Foo of Foo4283 | Bar

[<RequireQualifiedAccess>]
module Foo4284 =
    let foo: Foo4284 = Foo4284.Foo Foo4283.foo
