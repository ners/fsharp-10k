namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5414 =
    | Foo of Foo5413
    | Bar

[<RequireQualifiedAccess>]
module Foo5414 =
    let foo: Foo5414 = Foo5414.Foo Foo5413.foo

    let tryGetFoo (foo: Foo5414) : Foo5413 option =
        match foo with
        | Foo5414.Foo foo -> Some foo
        | Foo5414.Bar -> None
