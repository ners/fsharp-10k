namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7675 = Foo of Foo7674 | Bar

[<RequireQualifiedAccess>]
module Foo7675 =
    let foo: Foo7675 = Foo7675.Foo Foo7674.foo
