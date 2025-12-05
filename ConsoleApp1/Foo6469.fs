namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6469 =
    | Foo of Foo6468
    | Bar

[<RequireQualifiedAccess>]
module Foo6469 =
    let foo: Foo6469 = Foo6469.Foo Foo6468.foo

    let tryGetFoo (foo: Foo6469) : Foo6468 option =
        match foo with
        | Foo6469.Foo foo -> Some foo
        | Foo6469.Bar -> None
