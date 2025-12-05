namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8738 =
    | Foo of Foo8737
    | Bar

[<RequireQualifiedAccess>]
module Foo8738 =
    let foo: Foo8738 = Foo8738.Foo Foo8737.foo

    let tryGetFoo (foo: Foo8738) : Foo8737 option =
        match foo with
        | Foo8738.Foo foo -> Some foo
        | Foo8738.Bar -> None
