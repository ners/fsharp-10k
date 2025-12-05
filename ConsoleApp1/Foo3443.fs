namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3443 =
    | Foo of Foo3442
    | Bar

[<RequireQualifiedAccess>]
module Foo3443 =
    let foo: Foo3443 = Foo3443.Foo Foo3442.foo

    let tryGetFoo (foo: Foo3443) : Foo3442 option =
        match foo with
        | Foo3443.Foo foo -> Some foo
        | Foo3443.Bar -> None
