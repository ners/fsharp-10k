namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8492 =
    | Foo of Foo8491
    | Bar

[<RequireQualifiedAccess>]
module Foo8492 =
    let foo: Foo8492 = Foo8492.Foo Foo8491.foo

    let tryGetFoo (foo: Foo8492) : Foo8491 option =
        match foo with
        | Foo8492.Foo foo -> Some foo
        | Foo8492.Bar -> None
