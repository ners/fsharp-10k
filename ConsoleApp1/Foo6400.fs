namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6400 =
    | Foo of Foo6399
    | Bar

[<RequireQualifiedAccess>]
module Foo6400 =
    let foo: Foo6400 = Foo6400.Foo Foo6399.foo

    let tryGetFoo (foo: Foo6400) : Foo6399 option =
        match foo with
        | Foo6400.Foo foo -> Some foo
        | Foo6400.Bar -> None
