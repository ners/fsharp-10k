namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7808 = Foo of Foo7807 | Bar

[<RequireQualifiedAccess>]
module Foo7808 =
    let foo: Foo7808 = Foo7808.Foo Foo7807.foo
