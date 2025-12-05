namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9073 =
    | Foo of Foo9072
    | Bar

[<RequireQualifiedAccess>]
module Foo9073 =
    let foo: Foo9073 = Foo9073.Foo Foo9072.foo

    let tryGetFoo (foo: Foo9073) : Foo9072 option =
        match foo with
        | Foo9073.Foo foo -> Some foo
        | Foo9073.Bar -> None
