namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo230 =
    | Foo of Foo229
    | Bar

[<RequireQualifiedAccess>]
module Foo230 =
    let foo: Foo230 = Foo230.Foo Foo229.foo

    let tryGetFoo (foo: Foo230) : Foo229 option =
        match foo with
        | Foo230.Foo foo -> Some foo
        | Foo230.Bar -> None
