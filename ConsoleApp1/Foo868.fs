namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo868 =
    | Foo of Foo867
    | Bar

[<RequireQualifiedAccess>]
module Foo868 =
    let foo: Foo868 = Foo868.Foo Foo867.foo

    let tryGetFoo (foo: Foo868) : Foo867 option =
        match foo with
        | Foo868.Foo foo -> Some foo
        | Foo868.Bar -> None
