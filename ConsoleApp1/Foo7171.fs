namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7171 = Foo of Foo7170 | Bar

[<RequireQualifiedAccess>]
module Foo7171 =
    let foo: Foo7171 = Foo7171.Foo Foo7170.foo
