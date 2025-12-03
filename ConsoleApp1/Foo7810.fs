namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7810 = Foo of Foo7809 | Bar

[<RequireQualifiedAccess>]
module Foo7810 =
    let foo: Foo7810 = Foo7810.Foo Foo7809.foo
