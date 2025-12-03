namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3479 = Foo of Foo3478 | Bar

[<RequireQualifiedAccess>]
module Foo3479 =
    let foo: Foo3479 = Foo3479.Foo Foo3478.foo
