namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo904 =
    | Foo of Foo903
    | Bar

[<RequireQualifiedAccess>]
module Foo904 =
    let foo: Foo904 = Foo904.Foo Foo903.foo

    let tryGetFoo (foo: Foo904) : Foo903 option =
        match foo with
        | Foo904.Foo foo -> Some foo
        | Foo904.Bar -> None
