namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo469 =
    | Foo of Foo468
    | Bar

[<RequireQualifiedAccess>]
module Foo469 =
    let foo: Foo469 = Foo469.Foo Foo468.foo

    let tryGetFoo (foo: Foo469) : Foo468 option =
        match foo with
        | Foo469.Foo foo -> Some foo
        | Foo469.Bar -> None
