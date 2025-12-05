namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2893 =
    | Foo of Foo2892
    | Bar

[<RequireQualifiedAccess>]
module Foo2893 =
    let foo: Foo2893 = Foo2893.Foo Foo2892.foo

    let tryGetFoo (foo: Foo2893) : Foo2892 option =
        match foo with
        | Foo2893.Foo foo -> Some foo
        | Foo2893.Bar -> None
