namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3278 = Foo of Foo3277 | Bar

[<RequireQualifiedAccess>]
module Foo3278 =
    let foo: Foo3278 = Foo3278.Foo Foo3277.foo
