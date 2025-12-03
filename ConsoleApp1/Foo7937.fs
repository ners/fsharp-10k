namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7937 = Foo of Foo7936 | Bar

[<RequireQualifiedAccess>]
module Foo7937 =
    let foo: Foo7937 = Foo7937.Foo Foo7936.foo
