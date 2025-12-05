namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8019 =
    | Foo of Foo8018
    | Bar

[<RequireQualifiedAccess>]
module Foo8019 =
    let foo: Foo8019 = Foo8019.Foo Foo8018.foo

    let tryGetFoo (foo: Foo8019) : Foo8018 option =
        match foo with
        | Foo8019.Foo foo -> Some foo
        | Foo8019.Bar -> None
