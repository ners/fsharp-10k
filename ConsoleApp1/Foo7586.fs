namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7586 = Foo of Foo7585 | Bar

[<RequireQualifiedAccess>]
module Foo7586 =
    let foo: Foo7586 = Foo7586.Foo Foo7585.foo
