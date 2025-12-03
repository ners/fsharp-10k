namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3235 = Foo of Foo3234 | Bar

[<RequireQualifiedAccess>]
module Foo3235 =
    let foo: Foo3235 = Foo3235.Foo Foo3234.foo
