namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7419 = Foo of Foo7418 | Bar

[<RequireQualifiedAccess>]
module Foo7419 =
    let foo: Foo7419 = Foo7419.Foo Foo7418.foo
