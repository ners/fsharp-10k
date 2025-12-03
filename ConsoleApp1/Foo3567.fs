namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3567 = Foo of Foo3566 | Bar

[<RequireQualifiedAccess>]
module Foo3567 =
    let foo: Foo3567 = Foo3567.Foo Foo3566.foo
