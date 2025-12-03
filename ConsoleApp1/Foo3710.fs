namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3710 = Foo of Foo3709 | Bar

[<RequireQualifiedAccess>]
module Foo3710 =
    let foo: Foo3710 = Foo3710.Foo Foo3709.foo
