namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9422 =
    | Foo of Foo9421
    | Bar

[<RequireQualifiedAccess>]
module Foo9422 =
    let foo: Foo9422 = Foo9422.Foo Foo9421.foo

    let tryGetFoo (foo: Foo9422) : Foo9421 option =
        match foo with
        | Foo9422.Foo foo -> Some foo
        | Foo9422.Bar -> None
