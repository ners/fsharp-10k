namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3199 = Foo of Foo3198 | Bar

[<RequireQualifiedAccess>]
module Foo3199 =
    let foo: Foo3199 = Foo3199.Foo Foo3198.foo
