namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7259 = Foo of Foo7258 | Bar

[<RequireQualifiedAccess>]
module Foo7259 =
    let foo: Foo7259 = Foo7259.Foo Foo7258.foo
