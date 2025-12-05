namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8368 =
    | Foo of Foo8367
    | Bar

[<RequireQualifiedAccess>]
module Foo8368 =
    let foo: Foo8368 = Foo8368.Foo Foo8367.foo

    let tryGetFoo (foo: Foo8368) : Foo8367 option =
        match foo with
        | Foo8368.Foo foo -> Some foo
        | Foo8368.Bar -> None
