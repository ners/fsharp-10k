namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7633 = Foo of Foo7632 | Bar

[<RequireQualifiedAccess>]
module Foo7633 =
    let foo: Foo7633 = Foo7633.Foo Foo7632.foo
