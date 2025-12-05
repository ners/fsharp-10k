namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo874 =
    | Foo of Foo873
    | Bar

[<RequireQualifiedAccess>]
module Foo874 =
    let foo: Foo874 = Foo874.Foo Foo873.foo

    let tryGetFoo (foo: Foo874) : Foo873 option =
        match foo with
        | Foo874.Foo foo -> Some foo
        | Foo874.Bar -> None
