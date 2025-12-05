namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7704 =
    | Foo of Foo7703
    | Bar

[<RequireQualifiedAccess>]
module Foo7704 =
    let foo: Foo7704 = Foo7704.Foo Foo7703.foo

    let tryGetFoo (foo: Foo7704) : Foo7703 option =
        match foo with
        | Foo7704.Foo foo -> Some foo
        | Foo7704.Bar -> None
