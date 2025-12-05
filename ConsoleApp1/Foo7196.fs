namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7196 =
    | Foo of Foo7195
    | Bar

[<RequireQualifiedAccess>]
module Foo7196 =
    let foo: Foo7196 = Foo7196.Foo Foo7195.foo

    let tryGetFoo (foo: Foo7196) : Foo7195 option =
        match foo with
        | Foo7196.Foo foo -> Some foo
        | Foo7196.Bar -> None
