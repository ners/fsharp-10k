namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9413 =
    | Foo of Foo9412
    | Bar

[<RequireQualifiedAccess>]
module Foo9413 =
    let foo: Foo9413 = Foo9413.Foo Foo9412.foo

    let tryGetFoo (foo: Foo9413) : Foo9412 option =
        match foo with
        | Foo9413.Foo foo -> Some foo
        | Foo9413.Bar -> None
