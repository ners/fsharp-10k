namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3123 = Foo of Foo3122 | Bar

[<RequireQualifiedAccess>]
module Foo3123 =
    let foo: Foo3123 = Foo3123.Foo Foo3122.foo
