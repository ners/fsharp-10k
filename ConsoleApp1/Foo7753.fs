namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7753 =
    | Foo of Foo7752
    | Bar

[<RequireQualifiedAccess>]
module Foo7753 =
    let foo: Foo7753 = Foo7753.Foo Foo7752.foo

    let tryGetFoo (foo: Foo7753) : Foo7752 option =
        match foo with
        | Foo7753.Foo foo -> Some foo
        | Foo7753.Bar -> None
