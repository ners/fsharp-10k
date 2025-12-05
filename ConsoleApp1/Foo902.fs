namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo902 =
    | Foo of Foo901
    | Bar

[<RequireQualifiedAccess>]
module Foo902 =
    let foo: Foo902 = Foo902.Foo Foo901.foo

    let tryGetFoo (foo: Foo902) : Foo901 option =
        match foo with
        | Foo902.Foo foo -> Some foo
        | Foo902.Bar -> None
