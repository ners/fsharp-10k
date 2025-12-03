namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7676 = Foo of Foo7675 | Bar

[<RequireQualifiedAccess>]
module Foo7676 =
    let foo: Foo7676 = Foo7676.Foo Foo7675.foo
