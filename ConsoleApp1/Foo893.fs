namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo893 =
    | Foo of Foo892
    | Bar

[<RequireQualifiedAccess>]
module Foo893 =
    let foo: Foo893 = Foo893.Foo Foo892.foo

    let tryGetFoo (foo: Foo893) : Foo892 option =
        match foo with
        | Foo893.Foo foo -> Some foo
        | Foo893.Bar -> None
