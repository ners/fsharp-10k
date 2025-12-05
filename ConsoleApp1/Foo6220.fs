namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6220 =
    | Foo of Foo6219
    | Bar

[<RequireQualifiedAccess>]
module Foo6220 =
    let foo: Foo6220 = Foo6220.Foo Foo6219.foo

    let tryGetFoo (foo: Foo6220) : Foo6219 option =
        match foo with
        | Foo6220.Foo foo -> Some foo
        | Foo6220.Bar -> None
