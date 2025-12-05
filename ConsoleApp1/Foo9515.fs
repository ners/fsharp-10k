namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9515 =
    | Foo of Foo9514
    | Bar

[<RequireQualifiedAccess>]
module Foo9515 =
    let foo: Foo9515 = Foo9515.Foo Foo9514.foo

    let tryGetFoo (foo: Foo9515) : Foo9514 option =
        match foo with
        | Foo9515.Foo foo -> Some foo
        | Foo9515.Bar -> None
