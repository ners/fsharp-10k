namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3042 = Foo of Foo3041 | Bar

[<RequireQualifiedAccess>]
module Foo3042 =
    let foo: Foo3042 = Foo3042.Foo Foo3041.foo
