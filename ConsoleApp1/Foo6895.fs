namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6895 =
    | Foo of Foo6894
    | Bar

[<RequireQualifiedAccess>]
module Foo6895 =
    let foo: Foo6895 = Foo6895.Foo Foo6894.foo

    let tryGetFoo (foo: Foo6895) : Foo6894 option =
        match foo with
        | Foo6895.Foo foo -> Some foo
        | Foo6895.Bar -> None
