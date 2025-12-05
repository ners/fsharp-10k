namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2414 =
    | Foo of Foo2413
    | Bar

[<RequireQualifiedAccess>]
module Foo2414 =
    let foo: Foo2414 = Foo2414.Foo Foo2413.foo

    let tryGetFoo (foo: Foo2414) : Foo2413 option =
        match foo with
        | Foo2414.Foo foo -> Some foo
        | Foo2414.Bar -> None
