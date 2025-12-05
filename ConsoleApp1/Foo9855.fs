namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9855 =
    | Foo of Foo9854
    | Bar

[<RequireQualifiedAccess>]
module Foo9855 =
    let foo: Foo9855 = Foo9855.Foo Foo9854.foo

    let tryGetFoo (foo: Foo9855) : Foo9854 option =
        match foo with
        | Foo9855.Foo foo -> Some foo
        | Foo9855.Bar -> None
