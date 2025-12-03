namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7927 = Foo of Foo7926 | Bar

[<RequireQualifiedAccess>]
module Foo7927 =
    let foo: Foo7927 = Foo7927.Foo Foo7926.foo
