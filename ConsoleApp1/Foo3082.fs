namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3082 = Foo of Foo3081 | Bar

[<RequireQualifiedAccess>]
module Foo3082 =
    let foo: Foo3082 = Foo3082.Foo Foo3081.foo
