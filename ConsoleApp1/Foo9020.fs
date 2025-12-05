namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9020 =
    | Foo of Foo9019
    | Bar

[<RequireQualifiedAccess>]
module Foo9020 =
    let foo: Foo9020 = Foo9020.Foo Foo9019.foo

    let tryGetFoo (foo: Foo9020) : Foo9019 option =
        match foo with
        | Foo9020.Foo foo -> Some foo
        | Foo9020.Bar -> None
