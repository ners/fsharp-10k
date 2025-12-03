namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3384 = Foo of Foo3383 | Bar

[<RequireQualifiedAccess>]
module Foo3384 =
    let foo: Foo3384 = Foo3384.Foo Foo3383.foo
