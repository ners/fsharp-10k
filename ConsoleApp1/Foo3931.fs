namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3931 = Foo of Foo3930 | Bar

[<RequireQualifiedAccess>]
module Foo3931 =
    let foo: Foo3931 = Foo3931.Foo Foo3930.foo
