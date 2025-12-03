namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7762 = Foo of Foo7761 | Bar

[<RequireQualifiedAccess>]
module Foo7762 =
    let foo: Foo7762 = Foo7762.Foo Foo7761.foo
