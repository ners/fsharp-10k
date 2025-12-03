namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3122 = Foo of Foo3121 | Bar

[<RequireQualifiedAccess>]
module Foo3122 =
    let foo: Foo3122 = Foo3122.Foo Foo3121.foo
