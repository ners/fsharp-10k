namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7020 = Foo of Foo7019 | Bar

[<RequireQualifiedAccess>]
module Foo7020 =
    let foo: Foo7020 = Foo7020.Foo Foo7019.foo
