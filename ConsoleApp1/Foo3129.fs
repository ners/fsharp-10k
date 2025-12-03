namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3129 = Foo of Foo3128 | Bar

[<RequireQualifiedAccess>]
module Foo3129 =
    let foo: Foo3129 = Foo3129.Foo Foo3128.foo
