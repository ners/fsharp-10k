namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6717 =
    | Foo of Foo6716
    | Bar

[<RequireQualifiedAccess>]
module Foo6717 =
    let foo: Foo6717 = Foo6717.Foo Foo6716.foo

    let tryGetFoo (foo: Foo6717) : Foo6716 option =
        match foo with
        | Foo6717.Foo foo -> Some foo
        | Foo6717.Bar -> None
