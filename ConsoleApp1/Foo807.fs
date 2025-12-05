namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo807 =
    | Foo of Foo806
    | Bar

[<RequireQualifiedAccess>]
module Foo807 =
    let foo: Foo807 = Foo807.Foo Foo806.foo

    let tryGetFoo (foo: Foo807) : Foo806 option =
        match foo with
        | Foo807.Foo foo -> Some foo
        | Foo807.Bar -> None
