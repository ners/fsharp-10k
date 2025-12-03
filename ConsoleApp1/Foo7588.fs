namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7588 = Foo of Foo7587 | Bar

[<RequireQualifiedAccess>]
module Foo7588 =
    let foo: Foo7588 = Foo7588.Foo Foo7587.foo
