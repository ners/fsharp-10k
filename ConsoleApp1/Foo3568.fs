namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3568 = Foo of Foo3567 | Bar

[<RequireQualifiedAccess>]
module Foo3568 =
    let foo: Foo3568 = Foo3568.Foo Foo3567.foo
