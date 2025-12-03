namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3804 = Foo of Foo3803 | Bar

[<RequireQualifiedAccess>]
module Foo3804 =
    let foo: Foo3804 = Foo3804.Foo Foo3803.foo
