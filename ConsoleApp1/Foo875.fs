namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo875 =
    | Foo of Foo874
    | Bar

[<RequireQualifiedAccess>]
module Foo875 =
    let foo: Foo875 = Foo875.Foo Foo874.foo

    let tryGetFoo (foo: Foo875) : Foo874 option =
        match foo with
        | Foo875.Foo foo -> Some foo
        | Foo875.Bar -> None
