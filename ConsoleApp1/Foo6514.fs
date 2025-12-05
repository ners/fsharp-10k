namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6514 =
    | Foo of Foo6513
    | Bar

[<RequireQualifiedAccess>]
module Foo6514 =
    let foo: Foo6514 = Foo6514.Foo Foo6513.foo

    let tryGetFoo (foo: Foo6514) : Foo6513 option =
        match foo with
        | Foo6514.Foo foo -> Some foo
        | Foo6514.Bar -> None
