namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8701 =
    | Foo of Foo8700
    | Bar

[<RequireQualifiedAccess>]
module Foo8701 =
    let foo: Foo8701 = Foo8701.Foo Foo8700.foo

    let tryGetFoo (foo: Foo8701) : Foo8700 option =
        match foo with
        | Foo8701.Foo foo -> Some foo
        | Foo8701.Bar -> None
