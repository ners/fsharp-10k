namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9899 =
    | Foo of Foo9898
    | Bar

[<RequireQualifiedAccess>]
module Foo9899 =
    let foo: Foo9899 = Foo9899.Foo Foo9898.foo

    let tryGetFoo (foo: Foo9899) : Foo9898 option =
        match foo with
        | Foo9899.Foo foo -> Some foo
        | Foo9899.Bar -> None
