namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3316 = Foo of Foo3315 | Bar

[<RequireQualifiedAccess>]
module Foo3316 =
    let foo: Foo3316 = Foo3316.Foo Foo3315.foo
