namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7444 =
    | Foo of Foo7443
    | Bar

[<RequireQualifiedAccess>]
module Foo7444 =
    let foo: Foo7444 = Foo7444.Foo Foo7443.foo

    let tryGetFoo (foo: Foo7444) : Foo7443 option =
        match foo with
        | Foo7444.Foo foo -> Some foo
        | Foo7444.Bar -> None
