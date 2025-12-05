namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6373 =
    | Foo of Foo6372
    | Bar

[<RequireQualifiedAccess>]
module Foo6373 =
    let foo: Foo6373 = Foo6373.Foo Foo6372.foo

    let tryGetFoo (foo: Foo6373) : Foo6372 option =
        match foo with
        | Foo6373.Foo foo -> Some foo
        | Foo6373.Bar -> None
