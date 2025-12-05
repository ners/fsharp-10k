namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8559 =
    | Foo of Foo8558
    | Bar

[<RequireQualifiedAccess>]
module Foo8559 =
    let foo: Foo8559 = Foo8559.Foo Foo8558.foo

    let tryGetFoo (foo: Foo8559) : Foo8558 option =
        match foo with
        | Foo8559.Foo foo -> Some foo
        | Foo8559.Bar -> None
