namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7413 =
    | Foo of Foo7412
    | Bar

[<RequireQualifiedAccess>]
module Foo7413 =
    let foo: Foo7413 = Foo7413.Foo Foo7412.foo

    let tryGetFoo (foo: Foo7413) : Foo7412 option =
        match foo with
        | Foo7413.Foo foo -> Some foo
        | Foo7413.Bar -> None
