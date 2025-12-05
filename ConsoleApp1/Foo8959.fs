namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8959 =
    | Foo of Foo8958
    | Bar

[<RequireQualifiedAccess>]
module Foo8959 =
    let foo: Foo8959 = Foo8959.Foo Foo8958.foo

    let tryGetFoo (foo: Foo8959) : Foo8958 option =
        match foo with
        | Foo8959.Foo foo -> Some foo
        | Foo8959.Bar -> None
