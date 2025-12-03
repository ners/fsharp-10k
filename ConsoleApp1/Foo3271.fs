namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3271 = Foo of Foo3270 | Bar

[<RequireQualifiedAccess>]
module Foo3271 =
    let foo: Foo3271 = Foo3271.Foo Foo3270.foo
