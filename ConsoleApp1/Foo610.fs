namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo610 =
    | Foo of Foo609
    | Bar

[<RequireQualifiedAccess>]
module Foo610 =
    let foo: Foo610 = Foo610.Foo Foo609.foo

    let tryGetFoo (foo: Foo610) : Foo609 option =
        match foo with
        | Foo610.Foo foo -> Some foo
        | Foo610.Bar -> None
