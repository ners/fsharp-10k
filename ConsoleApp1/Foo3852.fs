namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3852 = Foo of Foo3851 | Bar

[<RequireQualifiedAccess>]
module Foo3852 =
    let foo: Foo3852 = Foo3852.Foo Foo3851.foo
