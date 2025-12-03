namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7946 = Foo of Foo7945 | Bar

[<RequireQualifiedAccess>]
module Foo7946 =
    let foo: Foo7946 = Foo7946.Foo Foo7945.foo
