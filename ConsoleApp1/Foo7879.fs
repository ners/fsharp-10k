namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7879 =
    | Foo of Foo7878
    | Bar

[<RequireQualifiedAccess>]
module Foo7879 =
    let foo: Foo7879 = Foo7879.Foo Foo7878.foo

    let tryGetFoo (foo: Foo7879) : Foo7878 option =
        match foo with
        | Foo7879.Foo foo -> Some foo
        | Foo7879.Bar -> None
