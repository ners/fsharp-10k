namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7775 = Foo of Foo7774 | Bar

[<RequireQualifiedAccess>]
module Foo7775 =
    let foo: Foo7775 = Foo7775.Foo Foo7774.foo
