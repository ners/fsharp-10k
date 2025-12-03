namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3821 = Foo of Foo3820 | Bar

[<RequireQualifiedAccess>]
module Foo3821 =
    let foo: Foo3821 = Foo3821.Foo Foo3820.foo
