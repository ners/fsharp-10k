namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo401 =
    | Foo of Foo400
    | Bar

[<RequireQualifiedAccess>]
module Foo401 =
    let foo: Foo401 = Foo401.Foo Foo400.foo

    let tryGetFoo (foo: Foo401) : Foo400 option =
        match foo with
        | Foo401.Foo foo -> Some foo
        | Foo401.Bar -> None
