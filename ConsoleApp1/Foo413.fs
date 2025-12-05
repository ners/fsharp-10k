namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo413 =
    | Foo of Foo412
    | Bar

[<RequireQualifiedAccess>]
module Foo413 =
    let foo: Foo413 = Foo413.Foo Foo412.foo

    let tryGetFoo (foo: Foo413) : Foo412 option =
        match foo with
        | Foo413.Foo foo -> Some foo
        | Foo413.Bar -> None
