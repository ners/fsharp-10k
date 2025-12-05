namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7890 =
    | Foo of Foo7889
    | Bar

[<RequireQualifiedAccess>]
module Foo7890 =
    let foo: Foo7890 = Foo7890.Foo Foo7889.foo

    let tryGetFoo (foo: Foo7890) : Foo7889 option =
        match foo with
        | Foo7890.Foo foo -> Some foo
        | Foo7890.Bar -> None
