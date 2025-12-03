namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7569 = Foo of Foo7568 | Bar

[<RequireQualifiedAccess>]
module Foo7569 =
    let foo: Foo7569 = Foo7569.Foo Foo7568.foo
