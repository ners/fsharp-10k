namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo984 =
    | Foo of Foo983
    | Bar

[<RequireQualifiedAccess>]
module Foo984 =
    let foo: Foo984 = Foo984.Foo Foo983.foo

    let tryGetFoo (foo: Foo984) : Foo983 option =
        match foo with
        | Foo984.Foo foo -> Some foo
        | Foo984.Bar -> None
