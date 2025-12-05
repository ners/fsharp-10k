namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo231 =
    | Foo of Foo230
    | Bar

[<RequireQualifiedAccess>]
module Foo231 =
    let foo: Foo231 = Foo231.Foo Foo230.foo

    let tryGetFoo (foo: Foo231) : Foo230 option =
        match foo with
        | Foo231.Foo foo -> Some foo
        | Foo231.Bar -> None
