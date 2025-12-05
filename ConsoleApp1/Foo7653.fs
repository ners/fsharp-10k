namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7653 =
    | Foo of Foo7652
    | Bar

[<RequireQualifiedAccess>]
module Foo7653 =
    let foo: Foo7653 = Foo7653.Foo Foo7652.foo

    let tryGetFoo (foo: Foo7653) : Foo7652 option =
        match foo with
        | Foo7653.Foo foo -> Some foo
        | Foo7653.Bar -> None
