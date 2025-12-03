namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7752 = Foo of Foo7751 | Bar

[<RequireQualifiedAccess>]
module Foo7752 =
    let foo: Foo7752 = Foo7752.Foo Foo7751.foo
