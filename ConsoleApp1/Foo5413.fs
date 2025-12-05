namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5413 =
    | Foo of Foo5412
    | Bar

[<RequireQualifiedAccess>]
module Foo5413 =
    let foo: Foo5413 = Foo5413.Foo Foo5412.foo

    let tryGetFoo (foo: Foo5413) : Foo5412 option =
        match foo with
        | Foo5413.Foo foo -> Some foo
        | Foo5413.Bar -> None
