namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9069 =
    | Foo of Foo9068
    | Bar

[<RequireQualifiedAccess>]
module Foo9069 =
    let foo: Foo9069 = Foo9069.Foo Foo9068.foo

    let tryGetFoo (foo: Foo9069) : Foo9068 option =
        match foo with
        | Foo9069.Foo foo -> Some foo
        | Foo9069.Bar -> None
