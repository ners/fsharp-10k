namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6413 =
    | Foo of Foo6412
    | Bar

[<RequireQualifiedAccess>]
module Foo6413 =
    let foo: Foo6413 = Foo6413.Foo Foo6412.foo

    let tryGetFoo (foo: Foo6413) : Foo6412 option =
        match foo with
        | Foo6413.Foo foo -> Some foo
        | Foo6413.Bar -> None
