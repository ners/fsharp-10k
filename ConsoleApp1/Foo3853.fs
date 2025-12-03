namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3853 = Foo of Foo3852 | Bar

[<RequireQualifiedAccess>]
module Foo3853 =
    let foo: Foo3853 = Foo3853.Foo Foo3852.foo
