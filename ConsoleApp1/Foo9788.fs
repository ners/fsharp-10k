namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9788 =
    | Foo of Foo9787
    | Bar

[<RequireQualifiedAccess>]
module Foo9788 =
    let foo: Foo9788 = Foo9788.Foo Foo9787.foo

    let tryGetFoo (foo: Foo9788) : Foo9787 option =
        match foo with
        | Foo9788.Foo foo -> Some foo
        | Foo9788.Bar -> None
