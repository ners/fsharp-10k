namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7738 =
    | Foo of Foo7737
    | Bar

[<RequireQualifiedAccess>]
module Foo7738 =
    let foo: Foo7738 = Foo7738.Foo Foo7737.foo

    let tryGetFoo (foo: Foo7738) : Foo7737 option =
        match foo with
        | Foo7738.Foo foo -> Some foo
        | Foo7738.Bar -> None
