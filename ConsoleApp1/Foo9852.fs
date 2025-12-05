namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9852 =
    | Foo of Foo9851
    | Bar

[<RequireQualifiedAccess>]
module Foo9852 =
    let foo: Foo9852 = Foo9852.Foo Foo9851.foo

    let tryGetFoo (foo: Foo9852) : Foo9851 option =
        match foo with
        | Foo9852.Foo foo -> Some foo
        | Foo9852.Bar -> None
