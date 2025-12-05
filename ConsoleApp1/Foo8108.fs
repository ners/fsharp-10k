namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8108 =
    | Foo of Foo8107
    | Bar

[<RequireQualifiedAccess>]
module Foo8108 =
    let foo: Foo8108 = Foo8108.Foo Foo8107.foo

    let tryGetFoo (foo: Foo8108) : Foo8107 option =
        match foo with
        | Foo8108.Foo foo -> Some foo
        | Foo8108.Bar -> None
