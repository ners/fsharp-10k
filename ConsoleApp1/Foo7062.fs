namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7062 = Foo of Foo7061 | Bar

[<RequireQualifiedAccess>]
module Foo7062 =
    let foo: Foo7062 = Foo7062.Foo Foo7061.foo
