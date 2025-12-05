namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9186 =
    | Foo of Foo9185
    | Bar

[<RequireQualifiedAccess>]
module Foo9186 =
    let foo: Foo9186 = Foo9186.Foo Foo9185.foo

    let tryGetFoo (foo: Foo9186) : Foo9185 option =
        match foo with
        | Foo9186.Foo foo -> Some foo
        | Foo9186.Bar -> None
