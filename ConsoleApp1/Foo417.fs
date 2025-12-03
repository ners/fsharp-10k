namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo417 = Foo of Foo416 | Bar

[<RequireQualifiedAccess>]
module Foo417 =
    let foo: Foo417 = Foo417.Foo Foo416.foo
