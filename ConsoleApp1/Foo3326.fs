namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3326 = Foo of Foo3325 | Bar

[<RequireQualifiedAccess>]
module Foo3326 =
    let foo: Foo3326 = Foo3326.Foo Foo3325.foo
