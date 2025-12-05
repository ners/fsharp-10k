namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9054 =
    | Foo of Foo9053
    | Bar

[<RequireQualifiedAccess>]
module Foo9054 =
    let foo: Foo9054 = Foo9054.Foo Foo9053.foo

    let tryGetFoo (foo: Foo9054) : Foo9053 option =
        match foo with
        | Foo9054.Foo foo -> Some foo
        | Foo9054.Bar -> None
