namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo487 =
    | Foo of Foo486
    | Bar

[<RequireQualifiedAccess>]
module Foo487 =
    let foo: Foo487 = Foo487.Foo Foo486.foo

    let tryGetFoo (foo: Foo487) : Foo486 option =
        match foo with
        | Foo487.Foo foo -> Some foo
        | Foo487.Bar -> None
