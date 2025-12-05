namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7880 =
    | Foo of Foo7879
    | Bar

[<RequireQualifiedAccess>]
module Foo7880 =
    let foo: Foo7880 = Foo7880.Foo Foo7879.foo

    let tryGetFoo (foo: Foo7880) : Foo7879 option =
        match foo with
        | Foo7880.Foo foo -> Some foo
        | Foo7880.Bar -> None
