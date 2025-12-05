namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo45 =
    | Foo of Foo44
    | Bar

[<RequireQualifiedAccess>]
module Foo45 =
    let foo: Foo45 = Foo45.Foo Foo44.foo

    let tryGetFoo (foo: Foo45) : Foo44 option =
        match foo with
        | Foo45.Foo foo -> Some foo
        | Foo45.Bar -> None
