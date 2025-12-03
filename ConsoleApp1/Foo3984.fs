namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3984 = Foo of Foo3983 | Bar

[<RequireQualifiedAccess>]
module Foo3984 =
    let foo: Foo3984 = Foo3984.Foo Foo3983.foo
