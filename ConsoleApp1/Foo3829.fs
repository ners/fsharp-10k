namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3829 =
    | Foo of Foo3828
    | Bar

[<RequireQualifiedAccess>]
module Foo3829 =
    let foo: Foo3829 = Foo3829.Foo Foo3828.foo

    let tryGetFoo (foo: Foo3829) : Foo3828 option =
        match foo with
        | Foo3829.Foo foo -> Some foo
        | Foo3829.Bar -> None
