namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3203 = Foo of Foo3202 | Bar

[<RequireQualifiedAccess>]
module Foo3203 =
    let foo: Foo3203 = Foo3203.Foo Foo3202.foo
