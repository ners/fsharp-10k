namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3704 = Foo of Foo3703 | Bar

[<RequireQualifiedAccess>]
module Foo3704 =
    let foo: Foo3704 = Foo3704.Foo Foo3703.foo
