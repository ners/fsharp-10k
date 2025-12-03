namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7021 = Foo of Foo7020 | Bar

[<RequireQualifiedAccess>]
module Foo7021 =
    let foo: Foo7021 = Foo7021.Foo Foo7020.foo
