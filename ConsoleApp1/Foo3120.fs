namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3120 = Foo of Foo3119 | Bar

[<RequireQualifiedAccess>]
module Foo3120 =
    let foo: Foo3120 = Foo3120.Foo Foo3119.foo
