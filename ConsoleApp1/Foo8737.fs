namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8737 =
    | Foo of Foo8736
    | Bar

[<RequireQualifiedAccess>]
module Foo8737 =
    let foo: Foo8737 = Foo8737.Foo Foo8736.foo

    let tryGetFoo (foo: Foo8737) : Foo8736 option =
        match foo with
        | Foo8737.Foo foo -> Some foo
        | Foo8737.Bar -> None
