namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8413 =
    | Foo of Foo8412
    | Bar

[<RequireQualifiedAccess>]
module Foo8413 =
    let foo: Foo8413 = Foo8413.Foo Foo8412.foo

    let tryGetFoo (foo: Foo8413) : Foo8412 option =
        match foo with
        | Foo8413.Foo foo -> Some foo
        | Foo8413.Bar -> None
