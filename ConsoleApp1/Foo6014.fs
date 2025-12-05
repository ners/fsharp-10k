namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6014 =
    | Foo of Foo6013
    | Bar

[<RequireQualifiedAccess>]
module Foo6014 =
    let foo: Foo6014 = Foo6014.Foo Foo6013.foo

    let tryGetFoo (foo: Foo6014) : Foo6013 option =
        match foo with
        | Foo6014.Foo foo -> Some foo
        | Foo6014.Bar -> None
