namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8434 =
    | Foo of Foo8433
    | Bar

[<RequireQualifiedAccess>]
module Foo8434 =
    let foo: Foo8434 = Foo8434.Foo Foo8433.foo

    let tryGetFoo (foo: Foo8434) : Foo8433 option =
        match foo with
        | Foo8434.Foo foo -> Some foo
        | Foo8434.Bar -> None
