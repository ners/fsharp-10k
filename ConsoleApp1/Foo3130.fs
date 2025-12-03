namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3130 = Foo of Foo3129 | Bar

[<RequireQualifiedAccess>]
module Foo3130 =
    let foo: Foo3130 = Foo3130.Foo Foo3129.foo
