namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6716 =
    | Foo of Foo6715
    | Bar

[<RequireQualifiedAccess>]
module Foo6716 =
    let foo: Foo6716 = Foo6716.Foo Foo6715.foo

    let tryGetFoo (foo: Foo6716) : Foo6715 option =
        match foo with
        | Foo6716.Foo foo -> Some foo
        | Foo6716.Bar -> None
