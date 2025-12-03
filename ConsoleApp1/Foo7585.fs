namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7585 = Foo of Foo7584 | Bar

[<RequireQualifiedAccess>]
module Foo7585 =
    let foo: Foo7585 = Foo7585.Foo Foo7584.foo
