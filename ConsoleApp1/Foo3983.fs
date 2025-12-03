namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3983 = Foo of Foo3982 | Bar

[<RequireQualifiedAccess>]
module Foo3983 =
    let foo: Foo3983 = Foo3983.Foo Foo3982.foo
