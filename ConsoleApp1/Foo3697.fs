namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3697 = Foo of Foo3696 | Bar

[<RequireQualifiedAccess>]
module Foo3697 =
    let foo: Foo3697 = Foo3697.Foo Foo3696.foo
