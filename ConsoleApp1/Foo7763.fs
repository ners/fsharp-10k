namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7763 = Foo of Foo7762 | Bar

[<RequireQualifiedAccess>]
module Foo7763 =
    let foo: Foo7763 = Foo7763.Foo Foo7762.foo
