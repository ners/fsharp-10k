namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo713 =
    | Foo of Foo712
    | Bar

[<RequireQualifiedAccess>]
module Foo713 =
    let foo: Foo713 = Foo713.Foo Foo712.foo

    let tryGetFoo (foo: Foo713) : Foo712 option =
        match foo with
        | Foo713.Foo foo -> Some foo
        | Foo713.Bar -> None
