namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8486 =
    | Foo of Foo8485
    | Bar

[<RequireQualifiedAccess>]
module Foo8486 =
    let foo: Foo8486 = Foo8486.Foo Foo8485.foo

    let tryGetFoo (foo: Foo8486) : Foo8485 option =
        match foo with
        | Foo8486.Foo foo -> Some foo
        | Foo8486.Bar -> None
