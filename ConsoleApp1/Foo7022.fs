namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7022 = Foo of Foo7021 | Bar

[<RequireQualifiedAccess>]
module Foo7022 =
    let foo: Foo7022 = Foo7022.Foo Foo7021.foo
