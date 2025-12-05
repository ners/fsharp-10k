namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6018 =
    | Foo of Foo6017
    | Bar

[<RequireQualifiedAccess>]
module Foo6018 =
    let foo: Foo6018 = Foo6018.Foo Foo6017.foo

    let tryGetFoo (foo: Foo6018) : Foo6017 option =
        match foo with
        | Foo6018.Foo foo -> Some foo
        | Foo6018.Bar -> None
