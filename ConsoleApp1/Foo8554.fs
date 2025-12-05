namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8554 =
    | Foo of Foo8553
    | Bar

[<RequireQualifiedAccess>]
module Foo8554 =
    let foo: Foo8554 = Foo8554.Foo Foo8553.foo

    let tryGetFoo (foo: Foo8554) : Foo8553 option =
        match foo with
        | Foo8554.Foo foo -> Some foo
        | Foo8554.Bar -> None
