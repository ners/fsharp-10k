namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8414 =
    | Foo of Foo8413
    | Bar

[<RequireQualifiedAccess>]
module Foo8414 =
    let foo: Foo8414 = Foo8414.Foo Foo8413.foo

    let tryGetFoo (foo: Foo8414) : Foo8413 option =
        match foo with
        | Foo8414.Foo foo -> Some foo
        | Foo8414.Bar -> None
