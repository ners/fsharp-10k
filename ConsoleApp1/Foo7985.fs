namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7985 = Foo of Foo7984 | Bar

[<RequireQualifiedAccess>]
module Foo7985 =
    let foo: Foo7985 = Foo7985.Foo Foo7984.foo
