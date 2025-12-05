namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo73 =
    | Foo of Foo72
    | Bar

[<RequireQualifiedAccess>]
module Foo73 =
    let foo: Foo73 = Foo73.Foo Foo72.foo

    let tryGetFoo (foo: Foo73) : Foo72 option =
        match foo with
        | Foo73.Foo foo -> Some foo
        | Foo73.Bar -> None
