namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7337 = Foo of Foo7336 | Bar

[<RequireQualifiedAccess>]
module Foo7337 =
    let foo: Foo7337 = Foo7337.Foo Foo7336.foo
