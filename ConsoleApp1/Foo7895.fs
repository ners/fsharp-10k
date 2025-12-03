namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7895 = Foo of Foo7894 | Bar

[<RequireQualifiedAccess>]
module Foo7895 =
    let foo: Foo7895 = Foo7895.Foo Foo7894.foo
