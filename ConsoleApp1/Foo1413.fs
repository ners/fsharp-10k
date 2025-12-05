namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1413 =
    | Foo of Foo1412
    | Bar

[<RequireQualifiedAccess>]
module Foo1413 =
    let foo: Foo1413 = Foo1413.Foo Foo1412.foo

    let tryGetFoo (foo: Foo1413) : Foo1412 option =
        match foo with
        | Foo1413.Foo foo -> Some foo
        | Foo1413.Bar -> None
