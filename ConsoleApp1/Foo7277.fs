namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7277 =
    | Foo of Foo7276
    | Bar

[<RequireQualifiedAccess>]
module Foo7277 =
    let foo: Foo7277 = Foo7277.Foo Foo7276.foo

    let tryGetFoo (foo: Foo7277) : Foo7276 option =
        match foo with
        | Foo7277.Foo foo -> Some foo
        | Foo7277.Bar -> None
