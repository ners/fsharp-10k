namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo554 =
    | Foo of Foo553
    | Bar

[<RequireQualifiedAccess>]
module Foo554 =
    let foo: Foo554 = Foo554.Foo Foo553.foo

    let tryGetFoo (foo: Foo554) : Foo553 option =
        match foo with
        | Foo554.Foo foo -> Some foo
        | Foo554.Bar -> None
