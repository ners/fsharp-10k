namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6515 =
    | Foo of Foo6514
    | Bar

[<RequireQualifiedAccess>]
module Foo6515 =
    let foo: Foo6515 = Foo6515.Foo Foo6514.foo

    let tryGetFoo (foo: Foo6515) : Foo6514 option =
        match foo with
        | Foo6515.Foo foo -> Some foo
        | Foo6515.Bar -> None
