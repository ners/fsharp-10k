namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7870 = Foo of Foo7869 | Bar

[<RequireQualifiedAccess>]
module Foo7870 =
    let foo: Foo7870 = Foo7870.Foo Foo7869.foo
