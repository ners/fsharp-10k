namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6017 =
    | Foo of Foo6016
    | Bar

[<RequireQualifiedAccess>]
module Foo6017 =
    let foo: Foo6017 = Foo6017.Foo Foo6016.foo

    let tryGetFoo (foo: Foo6017) : Foo6016 option =
        match foo with
        | Foo6017.Foo foo -> Some foo
        | Foo6017.Bar -> None
