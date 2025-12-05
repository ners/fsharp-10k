namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6016 =
    | Foo of Foo6015
    | Bar

[<RequireQualifiedAccess>]
module Foo6016 =
    let foo: Foo6016 = Foo6016.Foo Foo6015.foo

    let tryGetFoo (foo: Foo6016) : Foo6015 option =
        match foo with
        | Foo6016.Foo foo -> Some foo
        | Foo6016.Bar -> None
