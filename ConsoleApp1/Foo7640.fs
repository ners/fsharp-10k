namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7640 = Foo of Foo7639 | Bar

[<RequireQualifiedAccess>]
module Foo7640 =
    let foo: Foo7640 = Foo7640.Foo Foo7639.foo
