namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo595 =
    | Foo of Foo594
    | Bar

[<RequireQualifiedAccess>]
module Foo595 =
    let foo: Foo595 = Foo595.Foo Foo594.foo

    let tryGetFoo (foo: Foo595) : Foo594 option =
        match foo with
        | Foo595.Foo foo -> Some foo
        | Foo595.Bar -> None
