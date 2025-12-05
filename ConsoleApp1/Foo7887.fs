namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7887 =
    | Foo of Foo7886
    | Bar

[<RequireQualifiedAccess>]
module Foo7887 =
    let foo: Foo7887 = Foo7887.Foo Foo7886.foo

    let tryGetFoo (foo: Foo7887) : Foo7886 option =
        match foo with
        | Foo7887.Foo foo -> Some foo
        | Foo7887.Bar -> None
