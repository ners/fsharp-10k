namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7867 = Foo of Foo7866 | Bar

[<RequireQualifiedAccess>]
module Foo7867 =
    let foo: Foo7867 = Foo7867.Foo Foo7866.foo
