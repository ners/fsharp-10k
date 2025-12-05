namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6219 =
    | Foo of Foo6218
    | Bar

[<RequireQualifiedAccess>]
module Foo6219 =
    let foo: Foo6219 = Foo6219.Foo Foo6218.foo

    let tryGetFoo (foo: Foo6219) : Foo6218 option =
        match foo with
        | Foo6219.Foo foo -> Some foo
        | Foo6219.Bar -> None
