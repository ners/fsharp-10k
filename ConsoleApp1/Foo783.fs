namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo783 =
    | Foo of Foo782
    | Bar

[<RequireQualifiedAccess>]
module Foo783 =
    let foo: Foo783 = Foo783.Foo Foo782.foo

    let tryGetFoo (foo: Foo783) : Foo782 option =
        match foo with
        | Foo783.Foo foo -> Some foo
        | Foo783.Bar -> None
