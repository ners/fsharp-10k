namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7426 = Foo of Foo7425 | Bar

[<RequireQualifiedAccess>]
module Foo7426 =
    let foo: Foo7426 = Foo7426.Foo Foo7425.foo
