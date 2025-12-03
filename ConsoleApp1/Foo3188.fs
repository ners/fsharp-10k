namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3188 = Foo of Foo3187 | Bar

[<RequireQualifiedAccess>]
module Foo3188 =
    let foo: Foo3188 = Foo3188.Foo Foo3187.foo
