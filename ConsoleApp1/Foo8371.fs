namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8371 =
    | Foo of Foo8370
    | Bar

[<RequireQualifiedAccess>]
module Foo8371 =
    let foo: Foo8371 = Foo8371.Foo Foo8370.foo

    let tryGetFoo (foo: Foo8371) : Foo8370 option =
        match foo with
        | Foo8371.Foo foo -> Some foo
        | Foo8371.Bar -> None
