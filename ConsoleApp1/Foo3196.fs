namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3196 = Foo of Foo3195 | Bar

[<RequireQualifiedAccess>]
module Foo3196 =
    let foo: Foo3196 = Foo3196.Foo Foo3195.foo
