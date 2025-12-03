namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7880 = Foo of Foo7879 | Bar

[<RequireQualifiedAccess>]
module Foo7880 =
    let foo: Foo7880 = Foo7880.Foo Foo7879.foo
