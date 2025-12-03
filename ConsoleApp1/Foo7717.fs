namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7717 = Foo of Foo7716 | Bar

[<RequireQualifiedAccess>]
module Foo7717 =
    let foo: Foo7717 = Foo7717.Foo Foo7716.foo
