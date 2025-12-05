namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo486 =
    | Foo of Foo485
    | Bar

[<RequireQualifiedAccess>]
module Foo486 =
    let foo: Foo486 = Foo486.Foo Foo485.foo

    let tryGetFoo (foo: Foo486) : Foo485 option =
        match foo with
        | Foo486.Foo foo -> Some foo
        | Foo486.Bar -> None
