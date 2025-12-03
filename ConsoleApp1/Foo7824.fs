namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7824 = Foo of Foo7823 | Bar

[<RequireQualifiedAccess>]
module Foo7824 =
    let foo: Foo7824 = Foo7824.Foo Foo7823.foo
