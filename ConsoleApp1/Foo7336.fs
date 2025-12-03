namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7336 = Foo of Foo7335 | Bar

[<RequireQualifiedAccess>]
module Foo7336 =
    let foo: Foo7336 = Foo7336.Foo Foo7335.foo
