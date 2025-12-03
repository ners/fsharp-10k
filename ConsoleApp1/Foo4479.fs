namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4479 = Foo of Foo4478 | Bar

[<RequireQualifiedAccess>]
module Foo4479 =
    let foo: Foo4479 = Foo4479.Foo Foo4478.foo
