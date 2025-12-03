namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3447 = Foo of Foo3446 | Bar

[<RequireQualifiedAccess>]
module Foo3447 =
    let foo: Foo3447 = Foo3447.Foo Foo3446.foo
